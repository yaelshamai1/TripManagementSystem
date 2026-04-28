using backend.Moudels;

namespace backend.Repositories
{
    public interface IStudentsRepository
    {
        Task<List<Student>> GetAllAsync();
        Task<Student> GetByIdAsync(string id);
        Task AddAsync(Student student);
        //Task UpdateAsync(Student student);
        //Task DeleteAsync(string id);

    }
}
