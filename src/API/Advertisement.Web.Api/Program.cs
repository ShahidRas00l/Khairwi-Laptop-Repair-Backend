using Advertisement.Application.ServiceConfiguration;
using Advertisement.Domain.Entities.User;
using Advertisement.Infrastructure.CrossCutting.Logging;
using Advertisement.Infrastructure.Identity.Identity.Dtos;
using Advertisement.Infrastructure.Identity.Jwt;
using Advertisement.Infrastructure.Identity.ServiceConfiguration;
using Advertisement.Infrastructure.Persistence.ServiceConfiguration;
using Advertisement.SharedKernel.Extensions;
using Advertisement.Web.Api.Controllers.V1.UserManagement;
using Advertisement.WebFramework.Filters;
using Advertisement.WebFramework.Middlewares;
using Advertisement.WebFramework.ServiceConfiguration;
using Advertisement.WebFramework.Swagger;
using Carter;
using Microsoft.AspNetCore.Http.Features;
using Serilog;
using System.Diagnostics;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog(LoggingConfiguration.ConfigureLogger);

var configuration = builder.Configuration;

Activity.DefaultIdFormat = ActivityIdFormat.W3C;

builder.Services.Configure<IdentitySettings>(configuration.GetSection(nameof(IdentitySettings)));

var identitySettings = configuration.GetSection(nameof(IdentitySettings)).Get<IdentitySettings>();

// Configure FormOptions for large file uploads
builder.Services.Configure<FormOptions>(options =>
{
    options.ValueLengthLimit = int.MaxValue;
    options.MultipartBodyLengthLimit = 536870912; // 512 MB
    options.MultipartHeadersLengthLimit = int.MaxValue;
});

builder.Services.AddControllers(options =>
{
    options.Filters.Add(typeof(OkResultAttribute));
    options.Filters.Add(typeof(NotFoundResultAttribute));
    options.Filters.Add(typeof(ContentResultFilterAttribute));
    options.Filters.Add(typeof(ModelStateValidationAttribute));
    options.Filters.Add(typeof(BadRequestResultFilterAttribute));
    options.Filters.Add(typeof(CustomerRoleRestrictionFilter));

}).ConfigureApiBehaviorOptions(options =>
{
    options.SuppressModelStateInvalidFilter = true;
    options.SuppressMapClientErrors = true;
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwagger();
builder.Services.AddCarter(configurator: configurator => { configurator.WithEmptyValidators(); });

builder.Services.AddApplicationServices()
    .RegisterIdentityServices(identitySettings)
    .AddPersistenceServices(configuration)
    .AddWebFrameworkServices();

builder.Services.RegisterValidatorsAsServices();
builder.Services.AddExceptionHandler<ExceptionHandler>();
builder.Services.AddAutoMapper(typeof(User), typeof(JwtService), typeof(AccountController));

// Add CORS configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAnyOrigin", policy =>
    {
        policy.AllowAnyOrigin()  // Allow requests from any origin
            .AllowAnyMethod()      // Allow any HTTP method (GET, POST, etc.)
            .AllowAnyHeader();     // Allow any headers
    });
});

var app = builder.Build();

app.UseCors("AllowAnyOrigin");
//await app.ApplyMigrationsAsync();
await app.SeedDefaultUsersAsync();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseExceptionHandler(_ => { });
app.UseSwaggerAndUI();

app.MapCarter();
app.UseRouting();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

await app.RunAsync();



