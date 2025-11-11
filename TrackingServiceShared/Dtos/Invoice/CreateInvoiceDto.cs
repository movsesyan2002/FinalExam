namespace TrackingServiceShared.Dtos.Invoice;

public class CreateInvoiceDto
{
    public string? TrackingNumber { get; set; }
    public decimal WeightKg { get; set; }
    public decimal DistanceKm { get; set; }
    public string? CustomerEmail { get; set; }
}