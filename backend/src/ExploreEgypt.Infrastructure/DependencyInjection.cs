using ExploreEgypt.Application.Features.Authentication.Interfaces;
using ExploreEgypt.Application.Features.Booking.Interfaces;
using ExploreEgypt.Application.Features.Places.Interfaces;
using ExploreEgypt.Application.Features.Planner.Interfaces;
using ExploreEgypt.Application.Features.Companies.Interfaces;
using ExploreEgypt.Application.Features.CompanyReviews.Interfaces;
using ExploreEgypt.Application.Features.Facilities.Interfaces;
using ExploreEgypt.Application.Features.Favorites.Interfaces;
using ExploreEgypt.Application.Features.PlaceFees.Interfaces;
using ExploreEgypt.Application.Features.PlaceReviews.Interfaces;
using ExploreEgypt.Application.Features.Places.Interfaces;
using ExploreEgypt.Application.Features.Users.Interfaces;
using ExploreEgypt.Infrastructure.Catalog;
using ExploreEgypt.Infrastructure.Features.Companies;
using ExploreEgypt.Infrastructure.Features.Planner;
using ExploreEgypt.Infrastructure.Identity;
using ExploreEgypt.Infrastructure.Persistence;
using ExploreEgypt.Infrastructure.Persistence.Interceptors;
using ExploreEgypt.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace ExploreEgypt.Infrastructure;

/// <summary>Registers infrastructure services and persistence dependencies.</summary>
public static class DependencyInjection
{
    /// <summary>Adds database, identity, authentication, and catalog services.</summary>
    /// <param name="services">Application service collection.</param>
    /// <param name="configuration">Application configuration containing the connection string.</param>
    /// <returns>The same service collection for chaining.</returns>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "Database connection string 'DefaultConnection' was not found.");

        services.AddSingleton<SlowQueryInterceptor>();

        services.AddDbContext<ExploreEgyptDbContext>((serviceProvider, options) =>
        {
            options.UseSqlServer(connectionString);

            options.AddInterceptors(
                serviceProvider.GetRequiredService<SlowQueryInterceptor>());
        });

        services
            .AddIdentityCore<ApplicationUser>(options =>
            {
                options.Password.RequiredLength = 8;
                options.Password.RequireDigit = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = false;

                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan =
                    TimeSpan.FromMinutes(15);

                options.User.RequireUniqueEmail = true;
            })
            .AddRoles<ApplicationRole>()
            .AddEntityFrameworkStores<ExploreEgyptDbContext>()
            .AddSignInManager()
            .AddDefaultTokenProviders();

        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserManagementService, UserManagementService>();
        services.AddScoped<IFacilityTypeService, FacilityTypeService>();
        services.AddScoped<IFacilityService, FacilityService>();
        services.AddScoped<IPlaceFacilityService, PlaceFacilityService>();
        services.AddScoped<IPlaceFeeService, PlaceFeeService>();
        services.AddScoped<IFavoriteService, FavoriteService>();
        services.AddScoped<IPlaceReviewService, PlaceReviewService>();
        services.AddScoped<ICompanyReviewService, CompanyReviewService>();
        services.AddScoped<IPlaceCatalogService, PlaceCatalogService>();
        services.AddScoped<ICompanyDocumentStorage, LocalCompanyDocumentStorage>();
        services.AddScoped<ICompanyService, CompanyService>();
        services.AddScoped<IBookingService, BookingService>();

        services.AddScoped<IItineraryService, ItineraryService>();

        // The planner is rule-based by default: no key, no network call, no cost.
        // Setting Planner:Ai:ApiKey (user secrets or environment variable) switches
        // the registered provider to OpenRouter. No key means no AI provider.
        var plannerApiKey = configuration["Planner:Ai:ApiKey"];

        if (!string.IsNullOrWhiteSpace(plannerApiKey))
        {
            services.AddHttpClient<
                IAiTravelPlannerProvider,
                OpenRouterTravelPlannerProvider>(client =>
            {
                client.Timeout = TimeSpan.FromSeconds(60);
            });
        }
        else
        {
            services.AddScoped<IAiTravelPlannerProvider, RuleBasedTravelPlannerProvider>();
        }

        return services;
    }
}
