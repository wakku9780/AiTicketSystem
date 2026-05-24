using AiTicketSystem.Application.DTOs;

namespace AiTicketSystem.Application.Interfaces;

public interface IAiService
{
    Task<AiTicketAnalysisResponse>
        AnalyzeTicketAsync(
            string title,
            string description);
}