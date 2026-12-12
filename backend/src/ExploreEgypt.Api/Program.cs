
using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authorization;
using ExploreEgypt.Infrastructure;
using ExploreEgypt.Infrastructure.Identity;
using ExploreEgypt.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using ExploreEgypt.Api;
using ExploreEgypt.Api.Middlewares;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<BearerOpenApiTransformer>();
    options.AddOperationTransformer<BearerOpenApiTransformer>();
});

builder.Services.AddInfrastructure(builder.Configuration);

// Swagger Configuration
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    var xmlFile = $"{typeof(Program).Assembly.GetName().Name}.xml";
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, xmlFile));

    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Explore Egypt API",
        Version = "v1"
    });

    // JWT Authentication in Swagger
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your JWT token."
    });

    options.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] = []
        });
});

var jwtKey = builder.Configuration["Jwt:Key"]
    ?? throw new InvalidOperationException("JWT Key is missing.");

var jwtIssuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException("JWT Issuer is missing.");

var jwtAudience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException("JWT Audience is missing.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwtKey)),

            ValidateIssuer = true,
            ValidIssuer = jwtIssuer,

            ValidateAudience = true,
            ValidAudience = jwtAudience,

            ValidateLifetime = true,
            RequireExpirationTime = true,

            NameClaimType = ClaimTypes.Name,
            RoleClaimType = ClaimTypes.Role,

            ClockSkew = TimeSpan.FromSeconds(30)
        };

        options.Events = new JwtBearerEvents
        {
            OnTokenValidated = async context =>
            {
                var userIdValue = context.Principal?
                    .FindFirstValue(ClaimTypes.NameIdentifier);

                var tokenStamp = context.Principal?
                    .FindFirst("security_stamp")?.Value;

                if (!Guid.TryParse(userIdValue, out var userId) ||
                    string.IsNullOrWhiteSpace(tokenStamp))
                {
                    context.Fail("Invalid or revoked access token.");
                    return;
                }

                var userManager = context.HttpContext.RequestServices
                    .GetRequiredService<UserManager<ApplicationUser>>();

                var user = await userManager.FindByIdAsync(
                    userId.ToString());

                if (user is null ||
                    !user.IsActive ||
                    string.IsNullOrWhiteSpace(user.SecurityStamp) ||
                    !string.Equals(
                        user.SecurityStamp,
                        tokenStamp,
                        StringComparison.Ordinal))
                {
                    context.Fail("Invalid or revoked access token.");
                }
            }
        };
    });

builder.Services.AddAuthorization(options =>
{
    // Secure by default
    options.FallbackPolicy = new AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser()
        .Build();

    options.AddPolicy(
        "AdminOnly",
        policy => policy.RequireRole("Admin"));

    options.AddPolicy(
        "CompanyOnly",
        policy => policy.RequireRole("Company"));

    options.AddPolicy(
        "TravelerOnly",
        policy => policy.RequireRole("Traveler"));
});

var app = builder.Build();
app.UseMiddleware<ExceptionHandlingMiddleware>();
await IdentityRoleSeeder.SeedRolesAsync(
    app.Services,
    app.Configuration,
    app.Environment.IsDevelopment());

if (app.Environment.IsDevelopment())
{
    await CatalogReferenceDataSeeder.SeedAsync(app.Services);

    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Explore Egypt API v1");
    });

    app.MapOpenApi().AllowAnonymous();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
