namespace DogGroomingQueue.Application.DTOs.Requests;

public class EditAppointmentRequest
{
    public int? HaircutTypeId { get; set; }
    public DateTime? ScheduledAt { get; set; }
}
