using backend.Models;

namespace backend.Repositories
{
    public interface IStudentsRepository
    {
        Task<List<Student>> GetAllAsync();
        Task<Student> GetByIdAsync(string id);
        Task AddAsync(Student student);

    }
}
