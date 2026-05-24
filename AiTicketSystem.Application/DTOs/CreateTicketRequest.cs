namespace AiTicketSystem.Application.DTOs;

public class CreateTicketRequest
{
    public string Title { get; set; }

    public string Description { get; set; }

    public string Priority { get; set; }
}