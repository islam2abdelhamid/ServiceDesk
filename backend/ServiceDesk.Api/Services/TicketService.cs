using ServiceDesk.Api.Common;
using ServiceDesk.Api.Data;
using ServiceDesk.Api.DTOs.Requests;
using ServiceDesk.Api.Entities;
using ServiceDesk.Api.Interfaces;

namespace ServiceDesk.Api.Services;

public class TicketService(ServiceDeskDbContext dbContext, ILogger<TicketService> logger) : ITicketService
{
    public async Task<Result<int>> CreateTicket(CreateTicketDto createTicketDto, int userId, CancellationToken cancellationToken)
    {
        try
        {
            var ticket = new Ticket
            {
                Title = createTicketDto.Title,
                Description = createTicketDto.Description,
                RequesterId = userId
            };

            dbContext.Tickets.Add(ticket);
            await dbContext.SaveChangesAsync(cancellationToken);

            return Result<int>.Success(ticket.Id);
        }
        catch (System.Exception)
        {

            throw;
        }
    }
}