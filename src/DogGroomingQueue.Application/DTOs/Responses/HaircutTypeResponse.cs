namespace DogGroomingQueue.Application.DTOs.Responses;

public class HaircutTypeResponse
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public decimal BasePriceILS { get; set; }
}
