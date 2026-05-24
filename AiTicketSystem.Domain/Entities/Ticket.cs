namespace AiTicketSystem.Domain.Entities;

public class Ticket
{
    public Guid Id { get; set; }

    public string Title { get; set; }

    public string Description { get; set; }

    public string Status { get; set; }

    public string Priority { get; set; }

    public Guid CreatedByUserId { get; set; }

    public User CreatedByUser { get; set; }

    public DateTime CreatedAt { get; set; }

    public string? AiSummary { get; set; }

    public string? AiCategory { get; set; }
}