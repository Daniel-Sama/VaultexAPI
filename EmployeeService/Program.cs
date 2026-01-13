using EmployeeService.BusinessLogic;
using EmployeeService.BusinessLogic.Interfaces;
using EmployeeService.Configuration;
using EmployeeService.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IEmployeeManager, EmployeeManager>();
builder.Services.AddHttpClient<IOrganisationClient, OrganisationClient>(client =>
{
    client.BaseAddress = new Uri("https://localhost:7198");
});

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext
builder.Services.AddDbContext<EmployeeDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("EmployeeService")));

builder.Services.AddCors(options =>
{
    options.AddPolicy("VaultexAngularDev",
        policy => policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyMethod()
            .AllowAnyHeader());
});

builder.Services.Configure<DefaultOption>(builder.Configuration.GetSection("DefaultOptions"));

// Build app
var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// Middleware
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.UseCors("VaultexAngularDev");

app.Run();