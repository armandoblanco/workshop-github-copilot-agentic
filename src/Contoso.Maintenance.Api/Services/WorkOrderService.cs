using Contoso.Maintenance.Api.Data;
using Contoso.Maintenance.Api.Models;

namespace Contoso.Maintenance.Api.Services;

/// <summary>Reglas de negocio de las órdenes de mantenimiento.</summary>
public sealed class WorkOrderService(IMaintenanceRepository repository, TimeProvider timeProvider)
{
    public const int MaxTitleLength = 120;

    public IReadOnlyList<WorkOrder> GetAll() => repository.GetWorkOrders();

    public OperationResult<WorkOrder> GetById(int id)
    {
        var workOrder = repository.FindWorkOrder(id);
        return workOrder is null
            ? OperationResult<WorkOrder>.NotFound($"No existe la orden {id}.")
            : OperationResult<WorkOrder>.Success(workOrder);
    }

    public OperationResult<WorkOrder> Create(CreateWorkOrderRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return OperationResult<WorkOrder>.Invalid("El título es obligatorio.");
        }

        if (request.Title.Length > MaxTitleLength)
        {
            return OperationResult<WorkOrder>.Invalid(
                $"El título no puede superar {MaxTitleLength} caracteres.");
        }

        if (repository.FindEquipment(request.EquipmentId) is null)
        {
            return OperationResult<WorkOrder>.NotFound($"No existe el equipo {request.EquipmentId}.");
        }

        var workOrder = repository.AddWorkOrder(new WorkOrder
        {
            EquipmentId = request.EquipmentId,
            Title = request.Title.Trim(),
            Description = request.Description,
            Priority = request.Priority,
            Status = WorkOrderStatus.Open,
            ScheduledDate = request.ScheduledDate,
            CreatedAt = timeProvider.GetUtcNow()
        });

        return OperationResult<WorkOrder>.Success(workOrder);
    }

    public OperationResult<WorkOrder> ChangeStatus(int id, WorkOrderStatus newStatus)
    {
        var workOrder = repository.FindWorkOrder(id);
        if (workOrder is null)
        {
            return OperationResult<WorkOrder>.NotFound($"No existe la orden {id}.");
        }

        if (workOrder.Status == newStatus)
        {
            return OperationResult<WorkOrder>.Conflict($"La orden ya está en estado {newStatus}.");
        }

        if (!IsValidTransition(workOrder.Status, newStatus))
        {
            return OperationResult<WorkOrder>.Conflict(
                $"No se permite pasar de {workOrder.Status} a {newStatus}.");
        }

        workOrder.Status = newStatus;
        if (newStatus == WorkOrderStatus.Closed)
        {
            workOrder.ClosedAt = timeProvider.GetUtcNow();
        }

        return OperationResult<WorkOrder>.Success(workOrder);
    }

    /// <summary>
    /// Transiciones permitidas:
    /// Open puede pasar a InProgress, OnHold o Closed.
    /// InProgress puede pasar a OnHold o Closed.
    /// OnHold puede pasar a InProgress o Closed.
    /// Closed es un estado final.
    /// </summary>
    internal static bool IsValidTransition(WorkOrderStatus current, WorkOrderStatus next) => current switch
    {
        WorkOrderStatus.Open => next is WorkOrderStatus.InProgress or WorkOrderStatus.OnHold or WorkOrderStatus.Closed,
        WorkOrderStatus.InProgress => next is WorkOrderStatus.OnHold or WorkOrderStatus.Closed,
        WorkOrderStatus.OnHold => next is WorkOrderStatus.InProgress or WorkOrderStatus.Closed,
        WorkOrderStatus.Closed => next != WorkOrderStatus.Open,
        _ => false
    };
}
