using Contoso.Maintenance.Api.Data;
using Contoso.Maintenance.Api.Models;
using Contoso.Maintenance.Api.Services;

namespace Contoso.Maintenance.Api.Tests;

/// <summary>Reloj fijo para pruebas deterministas.</summary>
internal sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
{
    public override DateTimeOffset GetUtcNow() => now;
}

/// <summary>Crea servicios con datos controlados para cada prueba.</summary>
internal static class TestFactory
{
    public static readonly DateTimeOffset Now = new(2027, 1, 10, 14, 0, 0, TimeSpan.Zero);

    public static (WorkOrderService Service, InMemoryMaintenanceRepository Repository) CreateService()
    {
        var clock = new FixedTimeProvider(Now);
        var repository = new InMemoryMaintenanceRepository(clock, seed: false);
        repository.AddEquipment(new Equipment("BOM-001", "Bomba de prueba", EquipmentType.Pump, "Estación Norte"));
        return (new WorkOrderService(repository, clock), repository);
    }

    public static CreateWorkOrderRequest ValidRequest() => new(
        EquipmentId: "BOM-001",
        Title: "Cambio de sellos",
        Description: null,
        Priority: WorkOrderPriority.High,
        ScheduledDate: new DateOnly(2027, 1, 20));
}
