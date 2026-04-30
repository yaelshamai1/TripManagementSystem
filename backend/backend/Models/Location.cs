namespace backend.Models
{
    public class Location
    {
        public string UserId { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public DateTime LastUpdate { get; set; }

    }
    public class LocationInput
    {
        public string ID { get; set; }
        public CoordinateSet Coordinates { get; set; }
        public DateTime Time { get; set; }
    }

    public class CoordinateSet
    {
        public DMS Longitude { get; set; }
        public DMS Latitude { get; set; }
    }

    public class DMS
    {
        public int Degrees { get; set; }
        public int Minutes { get; set; }
        public int Seconds { get; set; }
        public double ToDecimal()
        {
            return Degrees + (Minutes / 60.0) + (Seconds / 3600.0);
        }
    }
}
