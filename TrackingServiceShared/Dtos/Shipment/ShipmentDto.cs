namespace TrackingServiceShared.Dtos.Shipment;

public class ShipmentDto
{
    public int Id { get; set; }
    public string? TrackingNumber { get; set; }
    public string? OriginCountry { get; set; } 
    public string? DestinationCountry { get; set; } 
    public string? CurrentStatus { get; set; } 
    public int CarrierId { get; set; }
    public int? WarehouseId { get; set; }
    public int? UserId { get; set; }
}