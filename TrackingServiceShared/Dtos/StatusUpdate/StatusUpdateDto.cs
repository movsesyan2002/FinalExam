namespace TrackingServiceShared.Dtos.StatusUpdate;

public class StatusUpdateDto
{
    public DateTimeOffset Timestamp { get; set; }
    public string? Location { get; set; } 
    public string? Status { get; set; } 
    public string? Note { get; set; }
}