using backend.Models;

namespace backend.Repositories
{
    public interface IClassesRepository
    {
        Task<List<Class>> GetAllAsync();

    }
}
