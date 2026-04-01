using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.EntityFrameworkCore;
using Task1.Endpoint;
using Task1.persistence;
using Task1.service.Service;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options => {
    options.UseSqlServer(builder.Configuration.GetConnectionString("MyDbContext"));
});
builder.Services.AddScoped<StateService>();
builder.Services.AddCors();

WebApplication app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

//app.UseHttpsRedirection();
app.UseCors(option =>
{
    option.AllowAnyOrigin()
          .AllowAnyMethod()
          .AllowAnyHeader();
});

RouteGroupBuilder apigroup = app.MapGroup("api");
apigroup.MapStateEndpoint();
app.MapGet("/", () => $"Running in {app.Environment.EnvironmentName}right now.");

app.Run();