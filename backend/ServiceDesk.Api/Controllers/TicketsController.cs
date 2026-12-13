using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ServiceDesk.Api.Common;
using ServiceDesk.Api.DTOs.Requests;
using ServiceDesk.Api.DTOs.Responses;
using ServiceDesk.Api.Interfaces;

namespace ServiceDesk.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TicketsController(ITicketService ticketService, ICurrentUser currentUser) : ControllerBase
    {

        [HttpGet]
        [Authorize(Policy = PermissionCodes.ListTickets)]
        [ProducesResponseType<PagedResult<TicketListItemResponse>>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetTickets([FromQuery] GetTicketsQuery query, CancellationToken cancellationToken)
        {
            var result = await ticketService.GetTickets(
                query,
                cancellationToken
            );

            return Ok(result);
        }

        [HttpPost]
        [Authorize(Policy = PermissionCodes.CreateTicket)]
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


        [HttpGet("{id:int}")]
        [Authorize(Policy = PermissionCodes.ViewTicket)]
        [ProducesResponseType<TicketItemResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        public async Task<IActionResult> GetTicketById(
    int id,
    CancellationToken cancellationToken)
        {
            if (currentUser.Id is null)
                return Unauthorized();

            var result = await ticketService.GetTicketById(
                id,
                cancellationToken
            );

            if (result.IsSuccess)
                return Ok(result.Data);

            return result.ErrorCode switch
            {
                ErrorCodes.TicketNotFound =>
                    NotFound(new { result.ErrorCode }),

                _ => Problem(statusCode: 500)
            };
        }


        [HttpPatch("{id:int}")]
        [Authorize(Policy = PermissionCodes.UpdateTicket)]
        [ProducesResponseType<UpdateTicketResponse>(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> UpdateTicket(int id, UpdateTicketDto updateTicketDto, CancellationToken cancellationToken)
        {
            var result = await ticketService.UpdateTicket(id, updateTicketDto, cancellationToken);

            if (result.IsSuccess) return Ok(result.Data);

            return result.ErrorCode switch
            {
                ErrorCodes.TicketNotFound =>
                    NotFound(new { result.ErrorCode }),

                _ => Problem(statusCode: 500)
            };
        }
    }
}