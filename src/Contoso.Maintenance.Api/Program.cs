using System.Text.Json.Serialization;
using Contoso.Maintenance.Api.Data;
using Contoso.Maintenance.Api.Endpoints;
using Contoso.Maintenance.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddProblemDetails();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddSingleton<IMaintenanceRepository, InMemoryMaintenanceRepository>(sp =>
    new InMemoryMaintenanceRepository(sp.GetRequiredService<TimeProvider>()));
builder.Services.AddSingleton<WorkOrderService>();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

app.MapGet("/", () => TypedResults.Ok(new
{
    service = "Contoso Energía | API de Órdenes de Mantenimiento",
    endpoints = new[] { "/api/equipment", "/api/work-orders" }
}));

app.MapEquipmentEndpoints();
app.MapWorkOrderEndpoints();

app.Run();

/// <summary>Expuesto para pruebas de integración.</summary>
public partial class Program;
