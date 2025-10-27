using Lab10_OsmarAE.Application.Features.Responses;
using Lab10_OsmarAE.Application.Features.Responses.Commands;
using Lab10_OsmarAE.Application.Interfaces;
using Lab10_OsmarAE.Domain.Entities;
using Lab10_OsmarAE.Domain.Interfaces;

namespace Lab10_OsmarAE.Application.Services;

public class ResponseService : IResponseService
{
    private readonly IUnitOfWork _unitOfWork;

    public ResponseService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ResponseDto> CreateResponseAsync(Guid ticketId, CreateResponseCommand command, Guid responderId)
    {
        // Validar que el ticket y el usuario existan
        var ticket = await _unitOfWork.Tickets.GetByIdAsync(ticketId) ?? throw new ApplicationException("Ticket no encontrado.");
        var responder = await _unitOfWork.Users.GetByIdAsync(responderId) ?? throw new ApplicationException("Usuario no encontrado.");

        // Crear la entidad de Dominio
        var response = new Response(command.Message, ticketId, responderId);
        
        await _unitOfWork.Responses.AddAsync(response);
        await _unitOfWork.SaveChangesAsync();

        return MapResponseToDto(response, responder.Username);
    }

    public async Task<IEnumerable<ResponseDto>> GetResponsesForTicketAsync(Guid ticketId)
    {
        var responses = await _unitOfWork.Responses.GetResponsesByTicketIdAsync(ticketId);
        var responseDtos = new List<ResponseDto>();

        foreach (var response in responses)
        {
            var responder = await _unitOfWork.Users.GetByIdAsync(response.ResponderId);
            responseDtos.Add(MapResponseToDto(response, responder?.Username ?? "N/A"));
        }
        
        return responseDtos;
    }

    private static ResponseDto MapResponseToDto(Response response, string username)
    {
        return new ResponseDto
        {
            ResponseId = response.ResponseId,
            Message = response.Message,
            CreatedAt = response.CreatedAt,
            ResponderUsername = username
        };
    }
}