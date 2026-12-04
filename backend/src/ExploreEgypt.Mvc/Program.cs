using ExploreEgypt.Mvc.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddHttpClient<IPlacesApiClient, PlacesApiClient>(client =>
{
    var baseAddress = builder.Configuration["PlacesApi:BaseUrl"];
    if (!Uri.TryCreate(baseAddress, UriKind.Absolute, out var apiBaseAddress))
    {
        throw new InvalidOperationException("The Places API base URL is missing or invalid.");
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

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
