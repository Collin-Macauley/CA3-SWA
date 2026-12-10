using System.Text.Json.Serialization;

namespace NeoTracker.Client.Models
{
    // classes matching NASA's JSON

    public class NeoFeed
    {
        [JsonPropertyName("element_count")]
        public int ElementCount { get; set; }

        // grouped by date
        [JsonPropertyName("near_earth_objects")]
        public Dictionary<string, List<NearEarthObject>> NearEarthObjects { get; set; } = new();
    }

    public class NearEarthObject
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = "";

        [JsonPropertyName("name")]
        public string Name { get; set; } = "";

        [JsonPropertyName("estimated_diameter")]
        public EstimatedDiameter EstimatedDiameter { get; set; } = new();

        [JsonPropertyName("is_potentially_hazardous_asteroid")]
        public bool IsPotentiallyHazardous { get; set; }

        [JsonPropertyName("close_approach_data")]
        public List<CloseApproach> CloseApproachData { get; set; } = new();
    }

    public class EstimatedDiameter
    {
        [JsonPropertyName("meters")]
        public DiameterRange Meters { get; set; } = new();
    }

    public class DiameterRange
    {
        [JsonPropertyName("estimated_diameter_min")]
        public double Min { get; set; }

        [JsonPropertyName("estimated_diameter_max")]
        public double Max { get; set; }
    }

    public class CloseApproach
    {
        [JsonPropertyName("close_approach_date")]
        public string Date { get; set; } = "";

        [JsonPropertyName("relative_velocity")]
        public RelativeVelocity RelativeVelocity { get; set; } = new();

        [JsonPropertyName("miss_distance")]
        public MissDistance MissDistance { get; set; } = new();
    }

    public class RelativeVelocity
    {
        [JsonPropertyName("kilometers_per_second")]
        public double KilometersPerSecond { get; set; }
    }

    public class MissDistance
    {
        [JsonPropertyName("lunar")]
        public double Lunar { get; set; }

        [JsonPropertyName("kilometers")]
        public double Kilometers { get; set; }
    }
}
