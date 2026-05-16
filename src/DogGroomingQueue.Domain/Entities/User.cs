namespace DogGroomingQueue.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
