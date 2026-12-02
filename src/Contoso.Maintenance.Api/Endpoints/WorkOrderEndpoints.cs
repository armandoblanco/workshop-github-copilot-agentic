using Contoso.Maintenance.Api.Models;
using Contoso.Maintenance.Api.Services;

namespace Contoso.Maintenance.Api.Endpoints;

/// <summary>Endpoints de órdenes de mantenimiento.</summary>
public static class WorkOrderEndpoints
{
    public static RouteGroupBuilder MapWorkOrderEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/work-orders").WithTags("WorkOrders");

        group.MapGet("/", (WorkOrderService service) =>
            TypedResults.Ok(service.GetAll()));

        group.MapGet("/{id:int}", (int id, WorkOrderService service) =>
            service.GetById(id).ToHttpResult());

        group.MapPost("/", (CreateWorkOrderRequest request, WorkOrderService service) =>
        {
            var result = service.Create(request);
            return result.IsSuccess
                ? Results.Created($"/api/work-orders/{result.Value!.Id}", result.Value)
                : result.ToHttpResult();
        });

        group.MapPatch("/{id:int}/status", (int id, ChangeStatusRequest request, WorkOrderService service) =>
            service.ChangeStatus(id, request.Status).ToHttpResult());

        return group;
    }
}
