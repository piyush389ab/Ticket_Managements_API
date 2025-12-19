using HelpDeskLite.API.DTOs.Tickets;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Ticket_Management_API.DTO;

using Ticket_Management_API.IService;

namespace Ticket_Management_API.Controllers
{
    [ApiController]
    [Route("api/tickets")]
    [Authorize]
    public class TicketsController : ControllerBase
    {
        private readonly ITicketService _service;

        public TicketsController(ITicketService service)
        {
            _service = service;
        }

     

        // POST /api/tickets (Create)
        [Authorize(Roles = "User")]
        [HttpPost]
        public async Task<IActionResult> Create(TicketCreateDto dto)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var ticket = await _service.CreateAsync(dto, userId);

            return Ok(new { success = true, data = ticket });
        }

        // GET /api/tickets/my
        [Authorize(Roles = "User")]
        [HttpGet("my")]
        public async Task<IActionResult> MyTickets([FromQuery] TicketFilterDto filter)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var (tickets, totalCount) =
                await _service.GetFilteredAsync(filter, userId, "User");

            return Ok(new
            {
                success = true,
                data = tickets,
                totalCount
            });
        }

        
        // POST /api/tickets/{id}/close (User/Admin)
        [HttpPost("{id}/close")]
        public async Task<IActionResult> Close(int id)
        {
            try
            {
                var userId = Guid.Parse(
                    User.FindFirstValue(ClaimTypes.NameIdentifier)!
                );
                var role = User.FindFirstValue(ClaimTypes.Role)!;

                await _service.CloseAsync(id, userId, role);

                return Ok(new
                {
                    success = true,
                    message = "Ticket closed successfully"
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


        // GET /api/tickets (Admin - all tickets)
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] TicketFilterDto filter)
        {
            var adminId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var (tickets, totalCount) =
                await _service.GetFilteredAsync(filter, adminId, "Admin");

            return Ok(new
            {
                success = true,
                data = tickets,
                totalCount
            });
        }

        // POST /api/tickets/{id}/assign
        [Authorize(Roles = "Admin")]
        [HttpPost("{id}/assign")]
        public async Task<IActionResult> Assign(int id, TicketAssignDto dto)
        {
            try
            {
                var adminId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

                await _service.AssignAsync(id, dto.AgentId, adminId);

                return Ok(new { success = true, message = "Ticket assigned" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { success = false, message = ex.Message });
            }
        }



        // GET /api/tickets/assigned-to-me
        [Authorize(Roles = "Agent")]
        [HttpGet("assigned-to-me")]
        public async Task<IActionResult> AssignedToMe([FromQuery] TicketFilterDto filter)
        {
            var agentId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var (tickets, totalCount) =
                await _service.GetFilteredAsync(filter, agentId, "Agent");

            return Ok(new
            {
                success = true,
                data = tickets,
                totalCount
            });
        }

        // POST /api/tickets/{id}/start
        [Authorize(Roles = "Agent")]
        [HttpPost("{id}/start")]
        public async Task<IActionResult> Start(int id)
        {
            try
            {
                var agentId = Guid.Parse(
                    User.FindFirstValue(ClaimTypes.NameIdentifier)!);

                await _service.StartAsync(id, agentId);

                return Ok(new
                {
                    success = true,
                    message = "Ticket started successfully"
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


        [HttpPost("{id}/resolve")]
        [Authorize(Roles = "Agent")]
        public async Task<IActionResult> Resolve(int id)
        {
            try
            {
                var agentId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
                await _service.ResolveAsync(id, agentId);

                return Ok(new
                {
                    success = true,
                    message = "Ticket resolved successfully"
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



        // GET /api/tickets/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var role = User.FindFirstValue(ClaimTypes.Role)!;

            var ticket = await _service.GetByIdAsync(id, userId, role);

            return Ok(new { success = true, data = ticket });
        }
    }
}
