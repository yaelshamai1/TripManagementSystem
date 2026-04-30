using backend.Models;
using Microsoft.AspNetCore.Mvc;
namespace backend.Repositories
{
    public interface ITeachersRepository
    {
        Task<List<Teacher>> GetAllAsync();
        Task AddAsync(Teacher teacher);
        Task<Teacher> GetByClassAsync(int classId);
        Task<Teacher> GetByIdAsync(string id);
        Task<List<Student>> GetTeacherStudentsAsync(string teacherId);
        Task<List<StudentWithLocation>> GetTeacherStudentsLocationAsync(string teacherId);

    }
}
