using AiTicketSystem.Application.DTOs;
using AiTicketSystem.Application.Interfaces;
using AiTicketSystem.Domain.Entities;
using AiTicketSystem.Infrastructure.Data;

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using System.Security.Claims;

namespace AiTicketSystem.API.Controllers;

[ApiController]
[Route("api/tickets")]
public class TicketController : ControllerBase
{
    private readonly AppDbContext _context;

    private readonly IAiService _aiService;

    public TicketController(
        AppDbContext context,
        IAiService aiService)
    {
        _context = context;

        _aiService = aiService;
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateTicket(
        CreateTicketRequest request)
    {
        // Get logged-in user id from JWT
        var userId =
            User.FindFirstValue(
                ClaimTypes.NameIdentifier);

        // AI Analysis
        var aiAnalysis =
            await _aiService
                .AnalyzeTicketAsync(
                    request.Title,
                    request.Description);

        var ticket = new Ticket
        {
            Id = Guid.NewGuid(),

            Title = request.Title,

            Description = request.Description,

            Priority = aiAnalysis.Priority,

            AiSummary =
                aiAnalysis.Summary,

            AiCategory =
                aiAnalysis.Category,

            Status = "Open",

            CreatedByUserId =
                Guid.Parse(userId),

            CreatedAt = DateTime.UtcNow
        };

        _context.Tickets.Add(ticket);

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message =
                "Ticket created successfully.",

            ticketId = ticket.Id,

            aiAnalysis
        });
    }


    [Authorize]
    [HttpGet("stats")]
    public async Task<IActionResult> GetStats()
    {
        var userId =
            User.FindFirstValue(
                ClaimTypes.NameIdentifier);

        var tickets =
            await _context.Tickets
                .Where(x =>
                    x.CreatedByUserId ==
                        Guid.Parse(userId))
                .ToListAsync();

        var totalTickets =
            tickets.Count;

        var openTickets =
            tickets.Count(x =>
                x.Status == "Open");

        var closedTickets =
            tickets.Count(x =>
                x.Status == "Closed");

        return Ok(new
        {
            totalTickets,

            openTickets,

            closedTickets
        });
    }

    [Authorize]
    [HttpGet("my")]
    public async Task<IActionResult> GetMyTickets()
    {
        var userId =
            User.FindFirstValue(
                ClaimTypes.NameIdentifier);

        var tickets =
            await _context.Tickets
                .Where(x =>
                    x.CreatedByUserId ==
                        Guid.Parse(userId))
                .OrderByDescending(x =>
                    x.CreatedAt)
                .Select(x => new
                {
                    x.Id,

                    x.Title,

                    x.Description,

                    x.Priority,

                    x.Status,

                    x.AiSummary,

                    x.AiCategory,

                    x.CreatedAt
                })
                .ToListAsync();

        return Ok(tickets);
    }

    [Authorize]
    [HttpPut("{ticketId}/status")]
    public async Task<IActionResult> UpdateStatus(
        Guid ticketId,
        UpdateTicketStatusRequest request)
    {
        var ticket =
            await _context.Tickets
                .FirstOrDefaultAsync(
                    x => x.Id == ticketId);

        if (ticket == null)
        {
            return NotFound(
                "Ticket not found.");
        }

        ticket.Status = request.Status;

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message =
                "Ticket status updated."
        });
    }

    [Authorize]
    [HttpDelete("{ticketId}")]
    public async Task<IActionResult> DeleteTicket(
    Guid ticketId)
    {
        var ticket =
            await _context.Tickets
                .FirstOrDefaultAsync(
                    x => x.Id == ticketId);

        if (ticket == null)
        {
            return NotFound(
                "Ticket not found.");
        }

        _context.Tickets.Remove(ticket);

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message =
                "Ticket deleted successfully."
        });
    }

    [Authorize]
    [HttpGet("{ticketId}")]
    public async Task<IActionResult> GetTicketById(
    Guid ticketId)
    {
        var ticket =
            await _context.Tickets
                .FirstOrDefaultAsync(
                    x => x.Id == ticketId);

        if (ticket == null)
        {
            return NotFound(
                "Ticket not found.");
        }

        return Ok(ticket);
    }
}