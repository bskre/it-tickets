namespace ItTickets.Api.Data.Entities;

public sealed class UserCategory
{
    public string UserId { get; set; } = null!;
    public int CategoryId { get; set; }

    public User User { get; set; } = null!;
    public Category Category { get; set; } = null!;
}
