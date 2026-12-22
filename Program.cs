using WorkPlanner.Api.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo {
        Title = "Work Planner Room", Version = "v1",
        Description = "Расчёт отделки одной комнаты. Примеры запросов приведены в README.md."
    });
    options.IncludeXmlComments(Path.Combine(AppContext.BaseDirectory, "WorkPlanner.Api.xml"));
});
builder.Services.AddSingleton<WorkService>();
builder.Services.AddHttpClient("peer", client =>
{
    client.BaseAddress = new Uri(builder.Configuration["PeerUrl"]!.TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromSeconds(6);
});
builder.Services.AddHttpClient("estimate", client =>
{
    var url = builder.Configuration["EstimateUrl"];
    if (!string.IsNullOrWhiteSpace(url))
        client.BaseAddress = new Uri(url.TrimEnd('/') + "/");
    client.Timeout = TimeSpan.FromSeconds(5);
});
var origin = builder.Configuration["FrontendOrigin"]!.TrimEnd('/');
builder.Services.AddCors(options => options.AddDefaultPolicy(policy =>
    policy.WithOrigins(origin).AllowAnyHeader().WithMethods("GET", "POST")));

var app = builder.Build();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseRouting();
app.UseCors();
app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();
