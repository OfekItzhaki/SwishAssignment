using DogGroomingQueue.Domain.Entities;

namespace DogGroomingQueue.Domain.Interfaces;

public interface IHaircutTypeRepository
{
    Task<List<HaircutType>> GetAllAsync();
    Task<bool> ExistsAsync(int id);
}
