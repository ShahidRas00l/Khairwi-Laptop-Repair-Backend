using Advertisement.Application.Contracts.Persistence;
using Advertisement.Application.Contracts.Services;
using Advertisement.Infrastructure.Persistence.Repositories.Common;
using Advertisement.Infrastructure.Persistence.Repositories;
using Advertisement.Infrastructure.Persistence.Services;
using Advertisement.Infrastructure.Persistence.Services.Dojo;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Advertisement.Infrastructure.Persistence.ServiceConfiguration;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddPersistenceServices(this IServiceCollection services,IConfiguration configuration)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IUserPermissionRepository, UserPermissionRepository>();
        services.AddScoped<IPermissionRepository, PermissionRepository>();
        services.AddScoped<IProductStockRepository, ProductStockRepository>();
        services.AddScoped<IOrderPaymentMethodLogRepository, OrderPaymentMethodLogRepository>();
        services.AddScoped<IDeviceLogRepository, DeviceLogRepository>();
        services.AddScoped<Advertisement.Application.Services.IDeviceLogService, Advertisement.Application.Services.DeviceLogService>();
        services.AddScoped<Advertisement.Application.Services.IStockManagementService, Advertisement.Application.Services.StockManagementService>();
        services.AddScoped<Advertisement.Application.Services.IPortalContextService, Advertisement.Application.Services.PortalContextService>();
        services.AddScoped<Advertisement.Application.Services.IOrderStockService, Advertisement.Application.Services.OrderStockService>();
        services.AddScoped<IFileService, FileService>();
        services.AddScoped<INotificationService, NotificationService>();
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options
                .UseSqlServer(configuration.GetConnectionString("SqlServer"));
        });

        var dojoSettings = configuration.GetSection(nameof(DojoSettings)).Get<DojoSettings>() ?? new DojoSettings();
        services.AddSingleton(dojoSettings);
        services.AddHttpClient(DojoPaymentService.HttpClientName, client =>
        {
            client.BaseAddress = new Uri(dojoSettings.BaseUrl);
        });
        services.AddScoped<IDojoPaymentService, DojoPaymentService>();

        return services;
    }

    public static async Task ApplyMigrationsAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetService<ApplicationDbContext>();

        if (context is null)
            throw new Exception("Database Context Not Found");

        await context.Database.MigrateAsync();
    }
}