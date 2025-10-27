using System.Security.Claims;
using Lab10_OsmarAE.Application.Features.Tickets.Commands;
using Lab10_OsmarAE.Application.Interfaces;
using Microsoft.AspNetCore.Authorization; 
using Microsoft.AspNetCore.Mvc;

namespace Lab10_OsmarAE.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateTicket(CreateTicketCommand command)
    {
        var userId = GetCurrentUserId();
        if (userId is null) return Unauthorized();

        var ticketDto = await _ticketService.CreateTicketAsync(command, userId.Value);

        return CreatedAtAction(nameof(GetTicketById), new { id = ticketDto.TicketId }, ticketDto);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetTicketById(Guid id)
    {
        var ticket = await _ticketService.GetTicketByIdAsync(id);

        if (ticket is null) return NotFound();

        var currentUserId = GetCurrentUserId();
    
        return Ok(ticket);
    }
    
    [HttpGet("user-tickets/{userId:guid}")] 
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> GetTicketsForUser(Guid userId)
    {
        var tickets = await _ticketService.GetTicketsForUserAsync(userId);
        return Ok(tickets);
    }

    private Guid? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (Guid.TryParse(userIdClaim, out var userId))
        {
            return userId;
        }
        return null;
    }
}