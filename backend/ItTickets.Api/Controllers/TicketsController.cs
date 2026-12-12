using ItTickets.Api.Data;
using ItTickets.Api.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ItTickets.Api.Controllers;

public record MessageDto(long At, string Who, string Text);

public record TicketDto(
    int Id,
    string Type,
    string Subject,
    string Desc,
    string Priority,
    string Category,
    string Author,
    string? Assignee,
    string Status,
    long Created,
    long? FirstAt,
    long? ResolvedAt,
    long PausedAt,
    long PausedTotal,
    List<MessageDto> Comments,
    List<MessageDto> Log);

public record CreateTicketRequest(
    string Type,
    string Subject,
    string Desc,
    string Priority,
    string Category);

[ApiController]
[Route("api/[controller]")]
public sealed class TicketsController(TicketsDbContext db) : ControllerBase
{
    private async Task<User?> GetMe(CancellationToken cancellationToken)
    {
        var id = Request.Headers["X-User-Id"].FirstOrDefault();
        return string.IsNullOrWhiteSpace(id)
            ? null
            : await db.Users.FirstOrDefaultAsync(user => user.Id == id, cancellationToken);
    }

    private IQueryable<Ticket> Full() => db.Tickets
        .AsNoTracking()
        .Include(ticket => ticket.Category)
        .Include(ticket => ticket.Comments)
        .Include(ticket => ticket.History);

    private static IQueryable<Ticket> Visible(IQueryable<Ticket> query, User me) => me.Role switch
    {
        "Заявитель" => query.Where(ticket => ticket.AuthorId == me.Id),
        "Исполнитель" => query.Where(ticket => ticket.AssigneeId == me.Id ||
            (ticket.AssigneeId == null && ticket.Category.Executors.Any(executor => executor.UserId == me.Id))),
        _ => query
    };

    private static TicketDto ToDto(Ticket ticket) => new(
        ticket.Id,
        ticket.Type,
        ticket.Subject,
        ticket.Description,
        ticket.Priority,
        ticket.Category.Name,
        ticket.AuthorId,
        ticket.AssigneeId,
        ticket.Status,
        ticket.Created,
        ticket.FirstAt,
        ticket.ResolvedAt,
        ticket.PausedAt ?? 0,
        ticket.PausedTotal,
        ticket.Comments
            .OrderBy(comment => comment.Created)
            .Select(comment => new MessageDto(comment.Created, comment.AuthorId, comment.Text))
            .ToList(),
        ticket.History
            .OrderBy(entry => entry.Created)
            .Select(entry => new MessageDto(entry.Created, entry.UserId, entry.Action))
            .ToList());

    [HttpGet]
    public async Task<ActionResult<List<TicketDto>>> GetAll(CancellationToken cancellationToken)
    {
        var me = await GetMe(cancellationToken);
        if (me is null)
        {
            return Unauthorized(new { message = "Не удалось определить пользователя. Передай заголовок X-User-Id." });
        }

        var tickets = await Visible(Full(), me)
            .OrderByDescending(ticket => ticket.Created)
            .ToListAsync(cancellationToken);

        return Ok(tickets.Select(ToDto).ToList());
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TicketDto>> GetById(int id, CancellationToken cancellationToken)
    {
        var me = await GetMe(cancellationToken);
        if (me is null)
        {
            return Unauthorized(new { message = "Не удалось определить пользователя. Передай заголовок X-User-Id." });
        }

        var ticket = await Visible(Full(), me)
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

        return ticket is null ? NotFound() : Ok(ToDto(ticket));
    }

    [HttpPost]
    public async Task<ActionResult<TicketDto>> Create(
        CreateTicketRequest request,
        CancellationToken cancellationToken)
    {
        var me = await GetMe(cancellationToken);
        if (me is null)
        {
            return Unauthorized(new { message = "Не удалось определить пользователя. Передай заголовок X-User-Id." });
        }

        if (string.IsNullOrWhiteSpace(request.Subject) || request.Subject.Trim().Length < 5 ||
            string.IsNullOrWhiteSpace(request.Desc))
        {
            return BadRequest(new { message = "Укажи тему длиной не менее 5 символов и описание." });
        }

        if (request.Type is not ("Инцидент" or "Запрос на обслуживание"))
        {
            return BadRequest(new { message = "Неизвестный тип заявки." });
        }

        if (!await db.SlaRules.AnyAsync(rule => rule.Priority == request.Priority, cancellationToken))
        {
            return BadRequest(new { message = "Неизвестный приоритет." });
        }

        var category = await db.Categories
            .FirstOrDefaultAsync(item => item.Name == request.Category, cancellationToken);
        if (category is null)
        {
            return BadRequest(new { message = "Неизвестная категория." });
        }

        var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        var ticket = new Ticket
        {
            Type = request.Type,
            Subject = request.Subject.Trim(),
            Description = request.Desc.Trim(),
            Priority = request.Priority,
            CategoryId = category.Id,
            AuthorId = me.Id,
            AssigneeId = category.DefaultAssigneeId,
            Status = "Новая",
            Created = now
        };

        ticket.History.Add(new TicketHistoryEntry
        {
            UserId = me.Id,
            Action = "Заявка создана",
            Created = now
        });

        if (category.DefaultAssigneeId is not null)
        {
            var assignee = await db.Users.FirstOrDefaultAsync(
                user => user.Id == category.DefaultAssigneeId,
                cancellationToken);

            if (assignee is not null)
            {
                ticket.History.Add(new TicketHistoryEntry
                {
                    UserId = "u5",
                    Action = $"Автоназначение: {assignee.FullName}",
                    Created = now
                });
            }
        }

        db.Tickets.Add(ticket);
        await db.SaveChangesAsync(cancellationToken);

        var createdTicket = await Full()
            .FirstAsync(item => item.Id == ticket.Id, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, ToDto(createdTicket));
    }
}
