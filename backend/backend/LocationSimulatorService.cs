using backend.Controllers;
using backend.Models;
using backend.Repositories;

namespace backend
{
    public class LocationSimulatorService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public LocationSimulatorService(IServiceScopeFactory scopeFactory) => _scopeFactory = scopeFactory;
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var random = new Random();

            while (!stoppingToken.IsCancellationRequested)
            {
                using (var scope = _scopeFactory.CreateScope())
                {
                    var studentRepo = scope.ServiceProvider.GetRequiredService<IStudentsRepository>();
                    var locationsController = scope.ServiceProvider.GetRequiredService<LocationsController>();

                    var allStudents = await studentRepo.GetAllAsync();
                    foreach (var student in allStudents)
                    {
                        var simulatedInput = new LocationInput
                        {
                            ID = student.IdNumber,
                            Time = DateTime.UtcNow,
                            Coordinates = new CoordinateSet
                            {
                                Latitude = new DMS
                                {
                                    Degrees = 31,
                                    Minutes = 46,
                                    Seconds = random.Next(10, 20)
                                },
                                Longitude = new DMS
                                {
                                    Degrees = 35,
                                    Minutes = 11,
                                    Seconds = random.Next(30, 40)
                                }
                            }
                        };
                        await locationsController.UpdateLocation(simulatedInput);
                    };
                }

                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }
    }
}
