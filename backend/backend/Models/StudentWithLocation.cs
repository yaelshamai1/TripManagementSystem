namespace backend.Models
{
    public class StudentWithLocation : Student
    {
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public DateTime? LastUpdate { get; set; }
    }
}