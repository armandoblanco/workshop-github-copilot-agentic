using Contoso.Maintenance.Api.Models;

namespace Contoso.Maintenance.Api.Data;

/// <summary>Acceso a equipos y órdenes de mantenimiento.</summary>
public interface IMaintenanceRepository
{
    IReadOnlyList<Equipment> GetEquipment();

    Equipment? FindEquipment(string id);

    IReadOnlyList<WorkOrder> GetWorkOrders();

    WorkOrder? FindWorkOrder(int id);

    WorkOrder AddWorkOrder(WorkOrder workOrder);
}
