using ExploreEgypt.Mvc.Services;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHttpContextAccessor();
builder.Services.AddTransient<ApiBearerTokenHandler>();
builder.Services.AddTransient<ApiStartupRetryHandler>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/AccessDenied";
        options.Cookie.Name = "BeyondKemet.Auth";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.SlidingExpiration = true;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
    });
builder.Services.AddAuthorization();
builder.Services.AddHttpClient<IPlacesApiClient, PlacesApiClient>(client =>
{
    var baseAddress = builder.Configuration["PlacesApi:BaseUrl"];
    if (!Uri.TryCreate(baseAddress, UriKind.Absolute, out var apiBaseAddress))
    {
        throw new InvalidOperationException("The Places API base URL is missing or invalid.");
    }

    client.BaseAddress = apiBaseAddress;
}).AddHttpMessageHandler<ApiStartupRetryHandler>()
    .AddHttpMessageHandler<ApiBearerTokenHandler>();
builder.Services.AddHttpClient<IToursApiClient, ToursApiClient>(client =>
{
    var baseAddress = builder.Configuration["PlacesApi:BaseUrl"];
    if (!Uri.TryCreate(baseAddress, UriKind.Absolute, out var apiBaseAddress))
    {
        throw new InvalidOperationException("The Explore Egypt API base URL is missing or invalid.");
    }

    client.BaseAddress = apiBaseAddress;
}).AddHttpMessageHandler<ApiStartupRetryHandler>()
    .AddHttpMessageHandler<ApiBearerTokenHandler>();
builder.Services.AddHttpClient<ITravelerApiClient, TravelerApiClient>(client =>
{
    var baseAddress = builder.Configuration["PlacesApi:BaseUrl"];
    if (!Uri.TryCreate(baseAddress, UriKind.Absolute, out var apiBaseAddress))
    {
        throw new InvalidOperationException("The Explore Egypt API base URL is missing or invalid.");
    }

    client.BaseAddress = apiBaseAddress;
}).AddHttpMessageHandler<ApiStartupRetryHandler>()
    .AddHttpMessageHandler<ApiBearerTokenHandler>();
builder.Services.AddHttpClient<IBookingsApiClient, BookingsApiClient>(client =>
{
    var baseAddress = builder.Configuration["PlacesApi:BaseUrl"];
    if (!Uri.TryCreate(baseAddress, UriKind.Absolute, out var apiBaseAddress))
    {
        throw new InvalidOperationException("The Explore Egypt API base URL is missing or invalid.");
    }

    client.BaseAddress = apiBaseAddress;
}).AddHttpMessageHandler<ApiStartupRetryHandler>()
    .AddHttpMessageHandler<ApiBearerTokenHandler>();
builder.Services.AddHttpClient<IAccountSettingsApiClient, AccountSettingsApiClient>(client =>
{
    var baseAddress = builder.Configuration["PlacesApi:BaseUrl"];
    if (!Uri.TryCreate(baseAddress, UriKind.Absolute, out var apiBaseAddress))
    {
        throw new InvalidOperationException("The Explore Egypt API base URL is missing or invalid.");
    }

    client.BaseAddress = apiBaseAddress;
}).AddHttpMessageHandler<ApiStartupRetryHandler>()
    .AddHttpMessageHandler<ApiBearerTokenHandler>();
builder.Services.AddHttpClient<ICompanyApiClient, CompanyApiClient>(client =>
{
    var baseAddress = builder.Configuration["PlacesApi:BaseUrl"];
    if (!Uri.TryCreate(baseAddress, UriKind.Absolute, out var apiBaseAddress))
    {
        throw new InvalidOperationException("The Explore Egypt API base URL is missing or invalid.");
    }

    client.BaseAddress = apiBaseAddress;
}).AddHttpMessageHandler<ApiStartupRetryHandler>()
    .AddHttpMessageHandler<ApiBearerTokenHandler>();
builder.Services.AddHttpClient<IAdminApiClient, AdminApiClient>(client =>
{
    var baseAddress = builder.Configuration["PlacesApi:BaseUrl"];
    if (!Uri.TryCreate(baseAddress, UriKind.Absolute, out var apiBaseAddress))
    {
        throw new InvalidOperationException("The Explore Egypt API base URL is missing or invalid.");
    }

    client.BaseAddress = apiBaseAddress;
}).AddHttpMessageHandler<ApiStartupRetryHandler>()
    .AddHttpMessageHandler<ApiBearerTokenHandler>();
builder.Services.AddHttpClient<IPlaceReviewsApiClient, PlaceReviewsApiClient>(client =>
{
    var baseAddress = builder.Configuration["PlacesApi:BaseUrl"];
    if (!Uri.TryCreate(baseAddress, UriKind.Absolute, out var apiBaseAddress))
    {
        throw new InvalidOperationException("The Explore Egypt API base URL is missing or invalid.");
    }

    client.BaseAddress = apiBaseAddress;
}).AddHttpMessageHandler<ApiStartupRetryHandler>()
    .AddHttpMessageHandler<ApiBearerTokenHandler>();
builder.Services.AddHttpClient<ICompanyReviewsApiClient, CompanyReviewsApiClient>(client =>
{
    var baseAddress = builder.Configuration["PlacesApi:BaseUrl"];
    if (!Uri.TryCreate(baseAddress, UriKind.Absolute, out var apiBaseAddress))
    {
        throw new InvalidOperationException("The Explore Egypt API base URL is missing or invalid.");
    }

    client.BaseAddress = apiBaseAddress;
}).AddHttpMessageHandler<ApiStartupRetryHandler>()
    .AddHttpMessageHandler<ApiBearerTokenHandler>();
builder.Services.AddHttpClient<IItinerariesApiClient, ItinerariesApiClient>(client =>
{
    var baseAddress = builder.Configuration["PlacesApi:BaseUrl"];
    if (!Uri.TryCreate(baseAddress, UriKind.Absolute, out var apiBaseAddress))
    {
        throw new InvalidOperationException("The Explore Egypt API base URL is missing or invalid.");
    }

    client.BaseAddress = apiBaseAddress;
}).AddHttpMessageHandler<ApiStartupRetryHandler>()
    .AddHttpMessageHandler<ApiBearerTokenHandler>();
builder.Services.AddHttpClient<IAuthenticationApiClient, AuthenticationApiClient>(client =>
{
    var baseAddress = builder.Configuration["PlacesApi:BaseUrl"];
    if (!Uri.TryCreate(baseAddress, UriKind.Absolute, out var apiBaseAddress))
    {
        throw new InvalidOperationException("The Explore Egypt API base URL is missing or invalid.");
    }

    client.BaseAddress = apiBaseAddress;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
