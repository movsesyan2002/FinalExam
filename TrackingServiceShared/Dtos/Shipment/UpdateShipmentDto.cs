namespace TrackingServiceShared.Dtos.Shipment;

public class UpdateShipmentDto
{
    public string? DestinationCountry { get; set; }
    public int? WarehouseId { get; set; }
    public string? CurrentStatus { get; set; }
}