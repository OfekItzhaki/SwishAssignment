namespace DogGroomingQueue.Application.DTOs.Requests;

public class CreateAppointmentRequest
{
    public int HaircutTypeId { get; set; }
    public DateTime ScheduledAt { get; set; }
}
