namespace DogGroomingQueue.Domain.Entities;

public class HaircutType
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public decimal BasePriceILS { get; set; }
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
