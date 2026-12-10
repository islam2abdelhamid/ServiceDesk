using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceDesk.Api.DTOs.Requests;
using ServiceDesk.Api.DTOs.Responses;
using ServiceDesk.Api.Interfaces;

namespace ServiceDesk.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController(ITicketService ticketService, ICurrentUser currentUser) : ControllerBase
    {
        [Authorize]
        [HttpPost]
        [ProducesResponseType<CreateTicketResponse>(StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CreateTicket(CreateTicketDto createTicketDto, CancellationToken cancellationToken)
        {
            if (currentUser.Id == null) return Unauthorized();

            var result = await ticketService.CreateTicket(createTicketDto, currentUser.Id.Value, cancellationToken);

            if (!result.IsSuccess)
                return BadRequest(result.ErrorCode);

            return StatusCode(StatusCodes.Status201Created, result.Data);

        }
    }
}