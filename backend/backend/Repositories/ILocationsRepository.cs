using backend.Models;

public interface ILocationsRepository
{
    Task UpsertLocationAsync(Location location);
}