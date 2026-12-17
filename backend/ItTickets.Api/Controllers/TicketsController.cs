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

public record CreateCommentRequest(string Text);

public record UpdateTicketRequest(string? Assignee, string Status);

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
            AssigneeId = null,
            Status = "Новая",
            Created = now
        };

        ticket.History.Add(new TicketHistoryEntry
        {
            UserId = me.Id,
            Action = "Заявка создана",
            Created = now
        });

        db.Tickets.Add(ticket);
        await db.SaveChangesAsync(cancellationToken);

        var createdTicket = await Full()
            .FirstAsync(item => item.Id == ticket.Id, cancellationToken);

        return CreatedAtAction(nameof(GetById), new { id = ticket.Id }, ToDto(createdTicket));
    }

    [HttpPost("{id:int}/comments")]
    public async Task<ActionResult<MessageDto>> AddComment(
    int id,
    CreateCommentRequest request,
    CancellationToken cancellationToken)
{
    var me = await GetMe(cancellationToken);
    if (me is null)
        return Unauthorized(new { message = "Не удалось определить пользователя." });

    if (string.IsNullOrWhiteSpace(request.Text))
        return BadRequest(new { message = "Введите текст комментария." });

    // Проверяем, что пользователь может видеть эту заявку
    var canSeeTicket = await Visible(db.Tickets, me)
        .AnyAsync(ticket => ticket.Id == id, cancellationToken);

    if (!canSeeTicket)
        return NotFound();

    var comment = new TicketComment
    {
        TicketId = id,
        AuthorId = me.Id,
        Text = request.Text.Trim(),
        Created = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()
    };

    db.TicketComments.Add(comment);
    await db.SaveChangesAsync(cancellationToken);

    return Ok(new MessageDto(comment.Created, comment.AuthorId, comment.Text));
}

    [HttpPut("{id:int}")]
    public async Task<ActionResult<TicketDto>> Update(
        int id,
        UpdateTicketRequest request,
        CancellationToken cancellationToken)
    {
        var me = await GetMe(cancellationToken);
        if (me is null) return Unauthorized(new { message = "Не удалось определить пользователя." });

        var ticket = await db.Tickets
            .Include(item => item.History)
            .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (ticket is null) return NotFound();

        var manager = me.Role is "Руководитель" or "Администратор";
        var executor = me.Role == "Исполнитель";
        var applicant = me.Role == "Заявитель" && ticket.AuthorId == me.Id;
        var canTake = executor && ticket.AssigneeId is null && request.Assignee == me.Id && request.Status == "В работе";
        if (!manager && !canTake && !(executor && ticket.AssigneeId == me.Id) && !applicant)
            return Forbid();

        var validStatuses = new[] { "Новая", "В работе", "Ожидание", "Решена", "Закрыта" };
        if (!validStatuses.Contains(request.Status))
            return BadRequest(new { message = "Неизвестный статус заявки." });

        var executorTransition = ticket.Status switch
        {
            "Новая" => request.Status == "В работе",
            "В работе" => request.Status is "Ожидание" or "Решена",
            "Ожидание" => request.Status == "В работе",
            _ => false
        };
        var applicantTransition = ticket.Status == "Решена" &&
            (request.Status is "Закрыта" or "В работе");
        if (!manager && !canTake &&
            !(executor && ticket.AssigneeId == me.Id && executorTransition) &&
            !(applicant && applicantTransition && request.Assignee == ticket.AssigneeId))
            return BadRequest(new { message = "Недопустимый переход статуса." });

        if (!manager && request.Assignee != ticket.AssigneeId && !canTake)
            return Forbid();

        if (!manager && !(executor || applicant))
            return Forbid();

        if (!manager && executor && request.Status != ticket.Status && !canTake && ticket.AssigneeId != me.Id)
            return Forbid();

        if (!manager && applicant && request.Status != "Закрыта" && request.Status != "В работе")
            return Forbid();
        if (applicant && request.Status == "Закрыта" && ticket.Status != "Решена")
            return BadRequest(new { message = "Закрыть можно только решённую заявку." });
        if (applicant && request.Status == "В работе" && ticket.Status != "Решена")
            return BadRequest(new { message = "Вернуть в работу можно только решённую заявку." });

        if (request.Assignee is not null)
        {
            var assigneeExists = await db.Users.AnyAsync(
                user => user.Id == request.Assignee && user.Role == "Исполнитель", cancellationToken);
            if (!assigneeExists)
                return BadRequest(new { message = "Выбранный исполнитель не найден." });
        }

        var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        var oldAssignee = ticket.AssigneeId;
        var oldStatus = ticket.Status;
        ticket.AssigneeId = request.Assignee;
        ticket.Status = request.Status;

        if (request.Status == "В работе" && ticket.FirstAt is null)
            ticket.FirstAt = now;
        if (request.Status == "Ожидание" && oldStatus != "Ожидание")
            ticket.PausedAt = now;
        if (oldStatus == "Ожидание" && ticket.PausedAt is not null)
        {
            ticket.PausedTotal += now - ticket.PausedAt.Value;
            ticket.PausedAt = null;
        }
        if (request.Status == "Решена") ticket.ResolvedAt = now;
        if (oldStatus == "Решена" && request.Status == "В работе") ticket.ResolvedAt = null;

        if (oldAssignee != ticket.AssigneeId)
        {
            var assigneeName = ticket.AssigneeId is null
                ? "не назначен"
                : await db.Users.Where(user => user.Id == ticket.AssigneeId)
                    .Select(user => user.FullName).FirstAsync(cancellationToken);
            ticket.History.Add(new TicketHistoryEntry
            {
                UserId = me.Id,
                Action = $"Исполнитель: {assigneeName}",
                Created = now
            });
        }
        if (oldStatus != ticket.Status)
        {
            ticket.History.Add(new TicketHistoryEntry
            {
                UserId = me.Id,
                Action = $"Статус: {ticket.Status}",
                Created = now
            });
        }

        await db.SaveChangesAsync(cancellationToken);
        var updatedTicket = await Full().FirstAsync(item => item.Id == id, cancellationToken);
        return Ok(ToDto(updatedTicket));
    }
}
