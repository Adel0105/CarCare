using System.Text;
using CarCare.Application.Auth;
using CarCare.Application.Auth.Interfaces;
using CarCare.Application.Dashboard.Interfaces;
using CarCare.Application.Expenses.Interfaces;
using CarCare.Application.MaintenanceRecords.Interfaces;
using CarCare.Application.MaintenanceReminders.Interfaces;
using CarCare.Application.Vehicles.Interfaces;
using CarCare.Infrastructure.Auth;
using CarCare.Infrastructure.Dashboard;
using CarCare.Infrastructure.Expenses;
using CarCare.Infrastructure.MaintenanceRecords;
using CarCare.Infrastructure.MaintenanceReminders;
using CarCare.Infrastructure.Persistence;
using CarCare.Infrastructure.Vehicles;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace CarCare.Infrastructure;

public static class DependencyInjection
{
    private const string ConnectionStringName = "CarCare";

    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString(ConnectionStringName)
            ?? throw new InvalidOperationException(
                $"Connection string '{ConnectionStringName}' is not configured.");

        services.AddDbContext<CarCareDbContext>(options => options.UseSqlServer(connectionString));

        var jwtSection = configuration.GetSection(JwtOptions.SectionName);
        services.Configure<JwtOptions>(jwtSection);

        var jwtOptions = jwtSection.Get<JwtOptions>()
            ?? throw new InvalidOperationException("JWT configuration section 'Jwt' is missing.");

        if (string.IsNullOrWhiteSpace(jwtOptions.Key))
        {
            throw new InvalidOperationException(
                "JWT signing key is not configured. Set 'Jwt:Key' via User Secrets or environment variables.");
        }

        if (string.IsNullOrWhiteSpace(jwtOptions.Issuer) || string.IsNullOrWhiteSpace(jwtOptions.Audience))
        {
            throw new InvalidOperationException("JWT Issuer and Audience must be configured.");
        }

        services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.Key)),
                    ClockSkew = TimeSpan.FromMinutes(1),
                };
            });

        services.AddAuthorization();

        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
        services.AddScoped<IUserReadStore, UserReadStore>();
        services.AddScoped<IUserWriteStore, UserWriteStore>();
        services.AddScoped<IVehicleReadStore, VehicleReadStore>();
        services.AddScoped<IVehicleWriteStore, VehicleWriteStore>();
        services.AddScoped<IExpenseReadStore, ExpenseReadStore>();
        services.AddScoped<IExpenseWriteStore, ExpenseWriteStore>();
        services.AddScoped<IMaintenanceRecordReadStore, MaintenanceRecordReadStore>();
        services.AddScoped<IMaintenanceRecordWriteStore, MaintenanceRecordWriteStore>();
        services.AddScoped<IMaintenanceReminderReadStore, MaintenanceReminderReadStore>();
        services.AddScoped<IMaintenanceReminderWriteStore, MaintenanceReminderWriteStore>();
        services.AddScoped<IDashboardReadStore, DashboardReadStore>();

        return services;
    }
}
