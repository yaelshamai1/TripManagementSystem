using backend.Models;
using Dapper;
using Npgsql;

namespace backend.Repositories
{
    public class TeachersRepository : ITeachersRepository
    {
        private readonly IConfiguration _configuration;
        public TeachersRepository(IConfiguration configuration)
        {
            _configuration = configuration; 
        }

        private NpgsqlConnection GetConnection()
        {
           return new NpgsqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        }
        public async Task AddAsync(Teacher teacher)
        {
            using var connection = GetConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                var insertTeacherSql = @"INSERT INTO Teachers (IdNumber, FullName, ClassId) 
                                 VALUES (@IdNumber, @FullName, @ClassId)";
                await connection.ExecuteAsync(insertTeacherSql, teacher, transaction);

                var updateClassSql = "UPDATE Classes SET TeacherId = @TeacherId WHERE Id = @ClassId";
                await connection.ExecuteAsync(updateClassSql, new { TeacherId = teacher.IdNumber, ClassId = teacher.ClassId }, transaction);

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
        public async Task<Teacher> GetByClassAsync(int classId)
        {
            using var connection = GetConnection();
            var sql = "SELECT * FROM Teachers WHERE ClassId = @ClassId";
            return await connection.QueryFirstOrDefaultAsync<Teacher>(sql, new { ClassId = classId });
        }

        public async Task<List<Teacher>> GetAllAsync()
        {
            using var connection = GetConnection();
            return (await connection.QueryAsync<Teacher>("SELECT * FROM Teachers")).ToList();
        }

        public async Task<Teacher> GetByIdAsync(string id)
        {
            using var connection = GetConnection();
            var sql = "SELECT * FROM Teachers WHERE IdNumber = @Id";
            var teachers = await connection.QueryFirstOrDefaultAsync<Teacher>(sql, new { Id = id });
            return teachers;
        }

        public async Task<List<Student>> GetTeacherStudentsAsync(string teacherId)
        {
            using var connection = GetConnection();
            var sql = @"SELECT s.* FROM Students s
                JOIN Classes c ON s.ClassId = c.Id
                WHERE c.TeacherId = @Id";
            var students = await connection.QueryAsync<Student>(sql, new { Id = teacherId });
            return students.ToList();
        }

        public async Task<List<StudentWithLocation>> GetTeacherStudentsLocationAsync(string teacherId)
        {          
            var sql = @"
                SELECT s.*, l.Latitude, l.Longitude, l.LastUpdate 
                FROM Students s
                JOIN Classes c ON s.ClassId = c.Id
                LEFT JOIN Locations l ON s.IdNumber = l.UserId
                WHERE c.TeacherId = @Tid";

            using var connection = GetConnection();

            var studentsWithLocations = await connection.QueryAsync<StudentWithLocation>(sql, new { Tid = teacherId });

            return studentsWithLocations.ToList();
        }

    }
}