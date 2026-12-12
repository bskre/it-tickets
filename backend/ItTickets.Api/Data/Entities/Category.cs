namespace ItTickets.Api.Data.Entities;

public sealed class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = null!;
    public string? DefaultAssigneeId { get; set; }

    public User? DefaultAssignee { get; set; }
    public ICollection<UserCategory> Executors { get; set; } = new List<UserCategory>();
    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
