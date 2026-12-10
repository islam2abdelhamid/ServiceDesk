using ServiceDesk.Api.Common;
using ServiceDesk.Api.DTOs.Requests;

namespace ServiceDesk.Api.Interfaces;
public interface ITicketService
{
    Task<Result<int>> CreateTicket(CreateTicketDto createTicketDto, int userId, CancellationToken cancellationToken);
}