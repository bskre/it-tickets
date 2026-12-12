namespace ItTickets.Api.Data.Entities;

public sealed class SlaRule
{
    public string Priority { get; set; } = null!;
    public long ResponseMs { get; set; }
    public long ResolutionMs { get; set; }
    public string Mode { get; set; } = null!;

    public ICollection<Ticket> Tickets { get; set; } = new List<Ticket>();
}
