using HelpDeskLite.API.DTOs.Tickets;
using HelpDeskLite.API.Services.Comments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Ticket_Management_API.DTO;
using Ticket_Management_API.IService;

namespace HelpDeskLite.API.Controllers
{
    [ApiController]
    [Route("api/tickets/{ticketId}/comments")]
    [Authorize]
    public class TicketCommentsController : ControllerBase
    {
        private readonly ICommentService _service;

        public TicketCommentsController(ICommentService service)
        {
            _service = service;
        }

        // ADD COMMENT
        [HttpPost]
        public async Task<IActionResult> Add(
            int ticketId,
            TicketCommentCreateDto dto)
        {
            try
            {
                var userId = Guid.Parse(
                    User.FindFirstValue(ClaimTypes.NameIdentifier)!
                );

                var role = User.FindFirstValue(ClaimTypes.Role)!;

                await _service.AddCommentAsync(ticketId, dto, userId, role);

                return Ok(new
                {
                    success = true,
                    message = "Comment added successfully"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

        // GET COMMENTS
        [HttpGet]
        public async Task<IActionResult> GetComments(int ticketId)
        {
            try
            {
                var userId = Guid.Parse(
                    User.FindFirstValue(ClaimTypes.NameIdentifier)!
                );

                var role = User.FindFirstValue(ClaimTypes.Role)!;

                var comments = await _service.GetCommentsAsync(
                    ticketId,
                    userId,
                    role
                );

                return Ok(new
                {
                    success = true,
                    data = comments
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    success = false,
                    message = ex.Message
                });
            }
        }

    }
}
