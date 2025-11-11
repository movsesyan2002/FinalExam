namespace TrackingServiceShared.Dtos.Shipment;

public class CreateShipmentDto
{
    public string? TrackingNumber { get; set; } 
    public string? OriginCountry { get; set; } 
    public string? DestinationCountry { get; set; } 
    public int CarrierId { get; set; }
    public int? WarehouseId { get; set; }
    public int? UserId { get; set; }
}