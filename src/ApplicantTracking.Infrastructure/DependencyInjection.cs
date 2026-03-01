using ApplicantTracking.Domain.Repositories;
using ApplicantTracking.Infrastructure.Persistence;
using ApplicantTracking.Infrastructure.Repositories;
using ApplicantTracking.Infrastructure.Serialize;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ApplicantTracking.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("ApplicantTrackingDb");

        services.AddDbContext<ApplicantTrackingDbContext>(options =>
        {
            options.UseSqlServer(connectionString);
        });

        services.AddScoped<ICandidateRepository, CandidateRepository>();
        services.AddScoped<ITimelineRepository, TimelineRepository>();
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<ApplicantTrackingDbContext>());
        services.AddScoped<ICandidateSerializer, CandidateSerializer>();

        return services;
    }
}

