namespace TrackingServiceShared.Dtos.StatusUpdate;

public class CreateStatusUpdateDto
{
    public string TrackingNumber { get; set; } = default!;
    public string Location { get; set; } = default!;
    public string Status { get; set; } = default!;
    public string? Note { get; set; }
}