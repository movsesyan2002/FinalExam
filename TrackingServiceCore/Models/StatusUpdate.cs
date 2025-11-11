using TrackingServiceCore.Enums;

namespace TrackingServiceCore.Models;

public class StatusUpdate
{
    public int Id { get; set; }
    public int ShipmentId { get; set; }
    public Shipment? Shipment { get; set; }
    public DateTimeOffset Timestamp { get; set; }
    public string? Location { get; set; }
    public ShipmentStatus Status { get; set; }
    public string? Note { get; set; }
}