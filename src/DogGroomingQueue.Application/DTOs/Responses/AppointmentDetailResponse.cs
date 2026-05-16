namespace DogGroomingQueue.Application.DTOs.Responses;

public class AppointmentDetailResponse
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
