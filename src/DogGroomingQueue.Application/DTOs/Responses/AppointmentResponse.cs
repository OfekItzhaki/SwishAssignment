namespace DogGroomingQueue.Application.DTOs.Responses;

public class AppointmentResponse
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int HaircutTypeId { get; set; }
    public DateTime ScheduledAt { get; set; }
    public DateTime CreatedAt { get; set; }
}
