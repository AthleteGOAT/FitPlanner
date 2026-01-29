using Microsoft.AspNetCore.ResponseCompression;
using FitPlanner.Server.Data;
using Microsoft.EntityFrameworkCore;
using FitPlanner.Server.Hubs;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.AddDbContext<AppDbContext>(opt =>
{
    opt.UseSqlite(builder.Configuration.GetConnectionString("Default"));
});
builder.Services.AddSignalR();
builder.Services.AddScoped<FitPlanner.Server.Notifications.IWorkoutObserver, FitPlanner.Server.Notifications.WorkoutHubNotifier>();
builder.Services.AddScoped<FitPlanner.Server.Notifications.WorkoutEventPublisher>();
builder.Services.AddScoped<FitPlanner.Server.Services.WorkoutService>();
builder.Services.AddScoped<FitPlanner.Server.Services.IWorkoutService>(sp =>
{
    var core = sp.GetRequiredService<FitPlanner.Server.Services.WorkoutService>();
    var logger = sp.GetRequiredService<ILogger<FitPlanner.Server.Services.LoggingWorkoutService>>();
    return new FitPlanner.Server.Services.LoggingWorkoutService(core, logger);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseWebAssemblyDebugging();
}
else
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseBlazorFrameworkFiles();
app.UseStaticFiles();

app.UseRouting();


app.MapRazorPages();
app.MapControllers();
app.MapHub<WorkoutHub>("/hubs/workouts"); // dacă folosești SignalR
app.MapFallbackToFile("index.html");

app.Run();
