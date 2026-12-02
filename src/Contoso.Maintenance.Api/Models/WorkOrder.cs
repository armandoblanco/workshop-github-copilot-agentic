namespace Contoso.Maintenance.Api.Models;

/// <summary>Prioridad de una orden de mantenimiento.</summary>
public enum WorkOrderPriority
{
    Low,
    Medium,
    High,
    Critical
}

/// <summary>Estado de una orden de mantenimiento.</summary>
public enum WorkOrderStatus
{
    Open,
    InProgress,
    OnHold,
    Closed
}

/// <summary>Orden de mantenimiento sobre un equipo de campo.</summary>
public sealed class WorkOrder
{
    public int Id { get; init; }
    public required string EquipmentId { get; init; }
    public required string Title { get; init; }
    public string? Description { get; init; }
    public WorkOrderPriority Priority { get; init; }
    public WorkOrderStatus Status { get; set; }
    public DateOnly ScheduledDate { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public DateTimeOffset? ClosedAt { get; set; }
}

/// <summary>Datos para crear una orden de mantenimiento.</summary>
public sealed record CreateWorkOrderRequest(
    string EquipmentId,
    string Title,
    string? Description,
    WorkOrderPriority Priority,
    DateOnly ScheduledDate);

/// <summary>Datos para cambiar el estado de una orden.</summary>
public sealed record ChangeStatusRequest(WorkOrderStatus Status);
