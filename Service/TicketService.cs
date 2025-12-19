using HelpDeskLite.API.DTOs.Tickets;
using Ticket_Management_API.IRepository;
using Ticket_Management_API.IService;
using Ticket_Management_API.Models;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _ticketRepo;
    private readonly ITicketHistoryRepository _historyRepo;
    private readonly ICategoryRepository _categoryRepo;

    public TicketService(
        ITicketRepository ticketRepo,
        ITicketHistoryRepository historyRepo,
        ICategoryRepository categoryRepo)
    {
        _ticketRepo = ticketRepo;
        _historyRepo = historyRepo;
        _categoryRepo = categoryRepo;
    }

    // USER CREATE
    public async Task<Ticket> CreateAsync(TicketCreateDto dto, Guid userId)
    {
        var category = await _categoryRepo.GetByIdAsync(dto.CategoryId);
        if (category == null || !category.IsActive)
            throw new Exception("Invalid category");

        var lastNumber = await _ticketRepo.GetLastTicketNumberAsync();
        var ticketNo = $"TKT-{(lastNumber + 1).ToString("D5")}";

        var ticket = new Ticket
        {
            TicketNo = ticketNo,
            Title = dto.Title,
            Description = dto.Description,
            CategoryId = dto.CategoryId,
            Priority = dto.Priority,
            Status = "OPEN",
            CreatedByUserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        await _ticketRepo.AddAsync(ticket);
        await _ticketRepo.SaveAsync();

        return ticket;
    }

    // ADMIN ASSIGN
    public async Task AssignAsync(int ticketId, Guid agentId, Guid adminId)
    {
        var ticket = await _ticketRepo.GetByIdAsync(ticketId)
            ?? throw new Exception("Ticket not found");

        if (ticket.Status != "OPEN")
            throw new Exception("Only OPEN ticket can be assigned");

        var oldStatus = ticket.Status;

        ticket.AssignedToAgentId = agentId;
        ticket.Status = "ASSIGNED";
        ticket.UpdatedAt = DateTime.UtcNow;

        await AddHistory(ticket.Id, oldStatus, ticket.Status, adminId);
        await _ticketRepo.SaveAsync();
    }

    // AGENT START
    public async Task StartAsync(int ticketId, Guid agentId)
    {
        var ticket = await _ticketRepo.GetByIdAsync(ticketId)
            ?? throw new Exception("Ticket not found");

        if (ticket.AssignedToAgentId != agentId)
            throw new Exception("You are not assigned to this ticket");

        var status = ticket.Status?.Trim().ToUpper();

        if (status == "INPROGRESS")
            throw new Exception("Ticket already started");

        if (status != "ASSIGNED")
            throw new Exception("Only ASSIGNED ticket can be started");

        var oldStatus = ticket.Status;

        ticket.Status = "InProgress";
        ticket.UpdatedAt = DateTime.UtcNow;

        await AddHistory(ticket.Id, oldStatus, ticket.Status, agentId);
        await _ticketRepo.SaveAsync();
    }

    // AGENT RESOLVE
    public async Task ResolveAsync(int ticketId, Guid agentId)
    {
        var ticket = await _ticketRepo.GetByIdAsync(ticketId)
            ?? throw new Exception("Ticket not found");

        if (ticket.AssignedToAgentId != agentId)
            throw new Exception("You are not assigned to this ticket");

        var status = ticket.Status?.Trim().ToUpper();

        if (status == "RESOLVED")
            throw new Exception("Ticket already resolved");

        if (status != "INPROGRESS")
            throw new Exception("Ticket must be IN_PROGRESS to resolve");

        var oldStatus = ticket.Status;

        ticket.Status = "Resolved";
        ticket.UpdatedAt = DateTime.UtcNow;

        await AddHistory(ticket.Id, oldStatus, ticket.Status, agentId);
        await _ticketRepo.SaveAsync();
    }

    // USER CLOSE
    public async Task CloseAsync(int ticketId, Guid userId, string role)
    {
        var ticket = await _ticketRepo.GetByIdAsync(ticketId)
            ?? throw new Exception("Ticket not found");

        var status = ticket.Status?.Trim().ToUpper();

        if (status == "CLOSED")
            throw new Exception("Ticket already closed");

        if (status != "RESOLVED")
            throw new Exception("Only RESOLVED ticket can be closed");

        if (role == "User" && ticket.CreatedByUserId != userId)
            throw new Exception("Not allowed");

        var oldStatus = ticket.Status;

        ticket.Status = "Closed";
        ticket.UpdatedAt = DateTime.UtcNow;

        await AddHistory(ticket.Id, oldStatus, ticket.Status, userId);
        await _ticketRepo.SaveAsync();
    }

    //  FIXED HISTORY METHOD
    private async Task AddHistory(int ticketId, string oldStatus,string newStatus,Guid userId)

    {
        await _historyRepo.AddAsync(new TicketStatusHistory
        {
            TicketId = ticketId,
            OldStatus = oldStatus,
            NewStatus = newStatus,
            ChangedByUserId = userId,
            ChangedAt = DateTime.UtcNow
        });

        await _historyRepo.SaveAsync();
    }

    public async Task<(List<Ticket>, int)> GetFilteredAsync(TicketFilterDto filter, Guid userId, string role)
    {
        return await _ticketRepo.GetFilteredAsync(filter, userId, role);
    }

    public async Task<Ticket> GetByIdAsync(int ticketId, Guid userId, string role)
    {
        var ticket = await _ticketRepo.GetByIdAsync(ticketId)
            ?? throw new Exception("Ticket not found");

        if (role == "User" && ticket.CreatedByUserId != userId)
            throw new Exception("You are not allowed to view this ticket");

        if (role == "Agent" && ticket.AssignedToAgentId != userId)
            throw new Exception("You are not assigned to this ticket");

        return ticket;
    }
}
