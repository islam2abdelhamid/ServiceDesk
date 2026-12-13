using ServiceDesk.Api.Common;
using ServiceDesk.Api.DTOs.Requests;
using ServiceDesk.Api.DTOs.Responses;

namespace ServiceDesk.Api.Interfaces;
public interface ITicketService
{
    Task<Result<CreateTicketResponse>> CreateTicket(CreateTicketDto createTicketDto, int userId, CancellationToken cancellationToken);
    Task<PagedResult<TicketListItemResponse>> GetTickets(
    GetTicketsQuery query,
    CancellationToken cancellationToken);
    Task<Result<TicketItemResponse>> GetTicketById(int id, CancellationToken cancellationToken);
    Task<Result<UpdateTicketResponse>> UpdateTicket(int id, UpdateTicketDto updateTicketDto, CancellationToken cancellationToken);

}