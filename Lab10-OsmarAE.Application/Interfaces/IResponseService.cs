using Lab10_OsmarAE.Application.Features.Responses;
using Lab10_OsmarAE.Application.Features.Responses.Commands;

namespace Lab10_OsmarAE.Application.Interfaces;

public interface IResponseService
{
    Task<ResponseDto> CreateResponseAsync(Guid ticketId, CreateResponseCommand command, Guid responderId);
    Task<IEnumerable<ResponseDto>> GetResponsesForTicketAsync(Guid ticketId);
}