namespace Advertisement.Application.Features.Admin.Dto;

public record AdminDashboardResponse
{
    public int TotalClients { get; set; }

    public int ActiveClients { get; set; }

    public int TotalProjects { get; set; }

    public int InProgressProjects { get; set; }

    public decimal PendingInvoiceAmount { get; set; }

    public int PendingInvoices { get; set; }

    public decimal TotalRevenue { get; set; }
}