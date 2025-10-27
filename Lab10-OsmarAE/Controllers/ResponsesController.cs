using System.Security.Claims;
using Lab10_OsmarAE.Application.Features.Responses.Commands;
using Lab10_OsmarAE.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Lab10_OsmarAE.Controllers;

[ApiController]
[Authorize] 
public class ResponsesController : ControllerBase
{
    private readonly IResponseService _responseService;

    public ResponsesController(IResponseService responseService)
    {
        _responseService = responseService;
    }
    
    [HttpPost("api/tickets/{ticketId:guid}/responses")]
    public async Task<IActionResult> AddResponseToTicket(Guid ticketId, CreateResponseCommand command)
    {
        var responderId = GetCurrentUserId();
        if (responderId is null) return Unauthorized();

        try
        {
            var responseDto = await _responseService.CreateResponseAsync(ticketId, command, responderId.Value);
            return Ok(responseDto);
        }
        catch (ApplicationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("api/tickets/{ticketId:guid}/responses")]
    public async Task<IActionResult> GetResponsesForTicket(Guid ticketId)
    {
        var responses = await _responseService.GetResponsesForTicketAsync(ticketId);
        return Ok(responses);
    }
    
    private Guid? GetCurrentUserId()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}