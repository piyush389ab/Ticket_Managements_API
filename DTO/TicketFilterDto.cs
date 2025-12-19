namespace HelpDeskLite.API.DTOs.Tickets
{
    public class TicketFilterDto
    {
        public string? Status { get; set; }
        public string? Priority { get; set; }
        public int? CategoryId { get; set; }

        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        public string? Search { get; set; } // title or ticketNo

        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;

        public string SortBy { get; set; } = "createdAt";
        public string Order { get; set; } = "desc";
    }
}
