namespace Lab10_OsmarAE.Application.Features.Responses;

public class ResponseDto
{
    public Guid ResponseId { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public string ResponderUsername { get; set; } = string.Empty;
}