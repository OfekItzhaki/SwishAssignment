namespace DogGroomingQueue.Domain.Entities;

public class Appointment
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public int HaircutTypeId { get; set; }
    public DateTime ScheduledAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public User Customer { get; set; } = null!;
    public HaircutType HaircutType { get; set; } = null!;
}
