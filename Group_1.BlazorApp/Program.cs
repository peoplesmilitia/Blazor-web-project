using Group_1.BlazorApp.Components;
using Group_1ProjectSystem;
using Microsoft.EntityFrameworkCore;
using Group_1ProjectSystem.BLL.aviral;
using Group_1ProjectSystem.BLL.joe;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddTransient<Group_1ProjectSystem.BLL.ameer.ProgramService>();


// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddTransient<Group_1ProjectSystem.BLL.aviral.EmployeeService>();
builder.Services.AddTransient<Group_1ProjectSystem.BLL.esam.PositionBLL>();
builder.Services.AddTransient<EmployeeService>();
builder.Services.AddTransient<SchoolService>();

// ADDED Factory in AddDbContext
builder.Services.AddDbContextFactory<StarTEDContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("StarTEDDB")));
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
