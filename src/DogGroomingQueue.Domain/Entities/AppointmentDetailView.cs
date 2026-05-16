namespace DogGroomingQueue.Domain.Entities;

/// <summary>
/// Read-only model mapped to the vw_AppointmentDetails SQL VIEW.
/// Contains pre-calculated discount pricing.
/// </summary>
public class AppointmentDetailView
{
    public int AppointmentId { get; set; }
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public string HaircutTypeName { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public DateTime ScheduledAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public decimal BasePriceILS { get; set; }
    public decimal DiscountPercentage { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal FinalPriceILS { get; set; }
}
