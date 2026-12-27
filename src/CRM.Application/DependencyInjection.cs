using CRM.Application.Activities;
using CRM.Application.Auth;
using CRM.Application.Clients;
using CRM.Application.Dashboard;
using CRM.Application.Meetings;
using CRM.Application.Projects;
using CRM.Application.Tasks;
using CRM.Application.Users;
using Microsoft.Extensions.DependencyInjection;

namespace CRM.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);
        services.AddScoped<ActivityRecorder>();
        services.AddScoped<AuthService>();
        services.AddScoped<UserService>();
        services.AddScoped<ClientService>();
        services.AddScoped<ProjectService>();
        services.AddScoped<TaskService>();
        services.AddScoped<MeetingService>();
        services.AddScoped<DashboardService>();
        return services;
    }
}
