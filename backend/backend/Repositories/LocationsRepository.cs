using backend.Models;
using Dapper;
using Npgsql;

namespace backend.Repositories
{
    public class LocationsRepository : ILocationsRepository
    {
        private readonly IConfiguration _configuration;
        public LocationsRepository(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        private NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(_configuration.GetConnectionString("DefaultConnection"));
        }
        public async Task UpsertLocationAsync(Location location)
        {
            using var connection = GetConnection();
            var sql = @"
                INSERT INTO Locations (UserId, Latitude, Longitude, LastUpdate)
                VALUES (@UserId, @Latitude, @Longitude, @LastUpdate)
                ON CONFLICT (UserId) 
                DO UPDATE SET 
                    Latitude = @Latitude, 
                    Longitude = @Longitude, 
                    LastUpdate = @LastUpdate";

            await connection.ExecuteAsync(sql, location);
        }
    }
}
