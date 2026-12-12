namespace ItTickets.Api.Data.Entities;

public sealed class Ticket
{
    public int Id { get; set; }
    public string Type { get; set; } = null!;
    public string Subject { get; set; } = null!;
    public string Description { get; set; } = null!;
    public string Priority { get; set; } = null!;
    public int CategoryId { get; set; }
    public string AuthorId { get; set; } = null!;
    public string? AssigneeId { get; set; }
    public string Status { get; set; } = null!;
    public long Created { get; set; }
    public long? FirstAt { get; set; }
    public long? ResolvedAt { get; set; }
    public long? PausedAt { get; set; }
    public long PausedTotal { get; set; }

    public SlaRule SlaRule { get; set; } = null!;
    public Category Category { get; set; } = null!;
    public User Author { get; set; } = null!;
    public User? Assignee { get; set; }
    public ICollection<TicketComment> Comments { get; set; } = new List<TicketComment>();
    public ICollection<TicketHistoryEntry> History { get; set; } = new List<TicketHistoryEntry>();
}
