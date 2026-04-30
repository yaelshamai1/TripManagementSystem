using backend.Models;
using Dapper;
using Npgsql;

namespace backend.Repositories
{
    public class ClassesRepository : IClassesRepository
    {
        private readonly IConfiguration _configuration;
        public ClassesRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        private NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        }
        public async Task<List<Class>> GetAllAsync()
        {
            using var connection = GetConnection();
            return (await connection.QueryAsync<Class>("SELECT * FROM Classes")).ToList();
        }
    }
}
