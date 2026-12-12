namespace ItTickets.Api.Data.Entities;

public sealed class TicketHistoryEntry
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public string UserId { get; set; } = null!;
    public string Action { get; set; } = null!;
    public long Created { get; set; }

    public Ticket Ticket { get; set; } = null!;
    public User User { get; set; } = null!;
}
