// Application/DependencyInjection.cs
using Microsoft.Extensions.DependencyInjection;
using SysCare.Application.Patient;
using SysCare.Application.Professional;
using SysCare.Application.Appointment;
using SysCare.Application.Record;
using SysCare.Application.Auth;
using SysCare.Domain.Enums;

namespace SysCare.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<PatientUseCase>();
        services.AddScoped<ProfessionalUseCase>();
        services.AddScoped<AppointmentUseCase>();
        services.AddScoped<RecordUseCase>();
        services.AddScoped<AuthUseCase>();
        var role = new UserRole;
        return services;
    }
}
