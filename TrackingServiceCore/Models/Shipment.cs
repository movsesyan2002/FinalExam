using TrackingServiceCore.Enums;

namespace TrackingServiceCore.Models;

public class Shipment
{
    public int Id { get; set; }
    public string? TrackingNumber { get; set; } 
    public string? OriginCountry { get; set; }
    public string? DestinationCountry { get; set; }
    public ShipmentStatus CurrentStatus { get; set; } = ShipmentStatus.Created;

    // Optional — user who owns or created the shipment
    public int? UserId { get; set; }
    public User? User { get; set; }

    public int CarrierId { get; set; }
    public Carrier? Carrier { get; set; }

    public int? WarehouseId { get; set; }
    public Warehouse? Warehouse { get; set; }

    public List<StatusUpdate> StatusUpdates { get; set; } = new();
}