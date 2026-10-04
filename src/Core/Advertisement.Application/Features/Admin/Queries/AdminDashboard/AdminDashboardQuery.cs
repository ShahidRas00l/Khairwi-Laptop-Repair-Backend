using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Features.Admin.Dto;
using Advertisement.Application.Models.Common;
using Mediator;

namespace Advertisement.Application.Features.Admin.Queries.AdminDashboard;

public record AdminDashboardQuery : IRequest<OperationResult<AdminDashboardResponse>>
{
}

public class AdminDashboardQueryHandler(IUnitOfWork unitOfWork) : IRequestHandler<AdminDashboardQuery, OperationResult<AdminDashboardResponse>>
{
    public async ValueTask<OperationResult<AdminDashboardResponse>> Handle(AdminDashboardQuery request, CancellationToken cancellationToken)
    {

        var (pendingInvoices, pendingInvoicesAmount, totalRevenue) = await unitOfWork.OrderRepository.GetOrdersStatesAsync();

        var (activeClients, totalClients) = await unitOfWork.SupplierRepository.GetActiveSuppliersCountAsync();

        return OperationResult<AdminDashboardResponse>.SuccessResult(new AdminDashboardResponse
        {
            TotalProjects = 2,
            InProgressProjects = 2,
            PendingInvoiceAmount = pendingInvoicesAmount,
            PendingInvoices = pendingInvoices,
            TotalRevenue = totalRevenue,
            ActiveClients = activeClients,
            TotalClients = totalClients
        });
    }
}
