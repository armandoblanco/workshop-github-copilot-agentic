using Contoso.Maintenance.Api.Data;

namespace Contoso.Maintenance.Api.Endpoints;

/// <summary>Endpoints de consulta de equipos.</summary>
public static class EquipmentEndpoints
{
    public static RouteGroupBuilder MapEquipmentEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/equipment").WithTags("Equipment");

        group.MapGet("/", (IMaintenanceRepository repository) =>
            TypedResults.Ok(repository.GetEquipment()));

        group.MapGet("/{id}", (string id, IMaintenanceRepository repository) =>
        {
            var equipment = repository.FindEquipment(id);
            return equipment is null
                ? Results.Problem($"No existe el equipo {id}.", statusCode: StatusCodes.Status404NotFound)
                : Results.Ok(equipment);
        });

        return group;
    }
}
