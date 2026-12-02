namespace Contoso.Maintenance.Api.Models;

/// <summary>Tipo de equipo de campo.</summary>
public enum EquipmentType
{
    Pump,
    Compressor,
    Valve,
    Generator
}

/// <summary>Equipo de campo que puede recibir órdenes de mantenimiento.</summary>
public sealed record Equipment(string Id, string Name, EquipmentType Type, string Location);
