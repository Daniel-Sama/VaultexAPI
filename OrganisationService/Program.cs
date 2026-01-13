using Microsoft.EntityFrameworkCore;
using OrganisationService.BusinessLogic;
using OrganisationService.BusinessLogic.Interfaces;
using OrganisationService.Data;
using OrganisationService.Configuration;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddScoped<IOrganisationManager, OrganisationManager>();

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext
builder.Services.AddDbContext<OrganisationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("OrganisationService")));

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