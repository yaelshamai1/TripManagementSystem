using Npgsql;
using backend.Moudels;
using Dapper;

namespace backend.Repositories
{
    public class StudentsRepository : IStudentsRepository
    {
        private readonly IConfiguration _configuration;
        public StudentsRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task AddAsync(Student student)
        {
            using var connection = GetConnection();
            var sql = "INSERT INTO Students (IdNumber, FullName, ClassName, TeacherId)" +
                "VALUES (@IdNumber, @FullName, @ClassName, @TeacherId)";
            await connection.ExecuteAsync(sql, student);

        }

        public async Task<List<Student>> GetAllAsync()
        {
            using var connection = GetConnection();
            var sql = "SELECT * FROM Students";
            var students = await connection.QueryAsync<Student>(sql);
            return students.ToList();
        }

        public async Task<Student> GetByIdAsync(string id)
        {
            using var connection = GetConnection();
            var sql = "SELECT * FROM Students WHERE IdNumber = @Id";
            var students = await connection.QueryFirstOrDefaultAsync<Student>(sql, new { Id = id });
            return students;
        }

        private NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        }
    }
}
