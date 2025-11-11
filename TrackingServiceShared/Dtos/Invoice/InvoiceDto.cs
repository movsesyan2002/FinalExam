namespace TrackingServiceShared.Dtos.Invoice;

public class InvoiceDto
{
    public int Id { get; set; }
    public string? TrackingNumber { get; set; }
    public decimal TotalCost { get; set; }
    public DateTime CreatedAt { get; set; }
}