namespace ItTickets.Api.Data.Entities;

public sealed class TicketComment
{
    public int Id { get; set; }
    public int TicketId { get; set; }
    public string AuthorId { get; set; } = null!;
    public string Text { get; set; } = null!;
    public long Created { get; set; }

    public Ticket Ticket { get; set; } = null!;
    public User Author { get; set; } = null!;
}
