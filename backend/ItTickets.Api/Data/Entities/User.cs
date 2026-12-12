namespace ItTickets.Api.Data.Entities;

public sealed class User
{
    public string Id { get; set; } = null!;
    public string FullName { get; set; } = null!;
    public string Role { get; set; } = null!;

    public ICollection<UserCategory> Categories { get; set; } = new List<UserCategory>();
    public ICollection<Ticket> AuthoredTickets { get; set; } = new List<Ticket>();
    public ICollection<Ticket> AssignedTickets { get; set; } = new List<Ticket>();
    public ICollection<Category> DefaultCategories { get; set; } = new List<Category>();
    public ICollection<TicketComment> Comments { get; set; } = new List<TicketComment>();
    public ICollection<TicketHistoryEntry> HistoryEntries { get; set; } = new List<TicketHistoryEntry>();
}
