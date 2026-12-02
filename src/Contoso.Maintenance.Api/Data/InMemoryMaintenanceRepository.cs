using System.Collections.Concurrent;
using Contoso.Maintenance.Api.Models;

namespace Contoso.Maintenance.Api.Data;

/// <summary>
/// Repositorio en memoria con datos de ejemplo. Los datos se pierden al reiniciar la aplicación.
/// </summary>
public sealed class InMemoryMaintenanceRepository : IMaintenanceRepository
{
    private readonly ConcurrentDictionary<string, Equipment> _equipment = new();
    private readonly ConcurrentDictionary<int, WorkOrder> _workOrders = new();
    private int _nextWorkOrderId;

    public InMemoryMaintenanceRepository(TimeProvider timeProvider, bool seed = true)
    {
        if (seed)
        {
            Seed(timeProvider);
        }
    }

    public IReadOnlyList<Equipment> GetEquipment() =>
        _equipment.Values.OrderBy(e => e.Id).ToList();

    public Equipment? FindEquipment(string id) =>
        _equipment.TryGetValue(id, out var equipment) ? equipment : null;

    public IReadOnlyList<WorkOrder> GetWorkOrders() =>
        _workOrders.Values.OrderBy(w => w.Id).ToList();

    public WorkOrder? FindWorkOrder(int id) =>
        _workOrders.TryGetValue(id, out var workOrder) ? workOrder : null;

    public WorkOrder AddWorkOrder(WorkOrder workOrder)
    {
        var id = Interlocked.Increment(ref _nextWorkOrderId);
        var stored = new WorkOrder
        {
            Id = id,
            EquipmentId = workOrder.EquipmentId,
            Title = workOrder.Title,
            Description = workOrder.Description,
            Priority = workOrder.Priority,
            Status = workOrder.Status,
            ScheduledDate = workOrder.ScheduledDate,
            CreatedAt = workOrder.CreatedAt,
            ClosedAt = workOrder.ClosedAt
        };

        _workOrders[id] = stored;
        return stored;
    }

    /// <summary>Agrega un equipo. Útil para pruebas.</summary>
    public void AddEquipment(Equipment equipment) => _equipment[equipment.Id] = equipment;

    private void Seed(TimeProvider timeProvider)
    {
        var now = timeProvider.GetUtcNow();
        var today = DateOnly.FromDateTime(now.UtcDateTime);

        AddEquipment(new Equipment("BOM-001", "Bomba centrífuga P-101", EquipmentType.Pump, "Estación Norte"));
        AddEquipment(new Equipment("COM-002", "Compresor de gas K-201", EquipmentType.Compressor, "Planta Central"));
        AddEquipment(new Equipment("VAL-003", "Válvula de control V-305", EquipmentType.Valve, "Estación Norte"));
        AddEquipment(new Equipment("GEN-004", "Generador de respaldo G-12", EquipmentType.Generator, "Campo Sur"));

        AddWorkOrder(NewOrder("BOM-001", "Cambio de sellos mecánicos", WorkOrderPriority.High,
            WorkOrderStatus.Open, today.AddDays(-5), now.AddDays(-12)));
        AddWorkOrder(NewOrder("COM-002", "Inspección de vibraciones", WorkOrderPriority.Critical,
            WorkOrderStatus.InProgress, today.AddDays(-2), now.AddDays(-7)));
        AddWorkOrder(NewOrder("VAL-003", "Calibración del actuador", WorkOrderPriority.Medium,
            WorkOrderStatus.Open, today.AddDays(3), now.AddDays(-1)));
        AddWorkOrder(NewOrder("GEN-004", "Prueba de arranque mensual", WorkOrderPriority.Low,
            WorkOrderStatus.OnHold, today.AddDays(-10), now.AddDays(-20)));
        AddWorkOrder(NewOrder("BOM-001", "Lubricación de rodamientos", WorkOrderPriority.Medium,
            WorkOrderStatus.Closed, today.AddDays(-15), now.AddDays(-30), closedAt: now.AddDays(-14)));
        AddWorkOrder(NewOrder("COM-002", "Reemplazo de filtro de admisión", WorkOrderPriority.High,
            WorkOrderStatus.Open, today.AddDays(7), now));
    }

    private static WorkOrder NewOrder(
        string equipmentId,
        string title,
        WorkOrderPriority priority,
        WorkOrderStatus status,
        DateOnly scheduledDate,
        DateTimeOffset createdAt,
        DateTimeOffset? closedAt = null) => new()
    {
        EquipmentId = equipmentId,
        Title = title,
        Priority = priority,
        Status = status,
        ScheduledDate = scheduledDate,
        CreatedAt = createdAt,
        ClosedAt = closedAt
    };
}
