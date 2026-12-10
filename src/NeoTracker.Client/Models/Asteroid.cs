using System.Globalization;

namespace NeoTracker.Client.Models
{
    // One asteroid's close approach to Earth, flattened for display
    public class Asteroid
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public DateOnly Date { get; set; }
        public double DiameterMeters { get; set; }          // average of NASA's min and max estimate
        public double SpeedKmPerSecond { get; set; }
        public double MissDistanceKm { get; set; }
        public double MissDistanceLunar { get; set; }       // in Earth-Moon distances
        public bool IsHazardous { get; set; }

        public string SizeComparison => DescribeSize(DiameterMeters);

        // familiar objects used to describe an asteroid's size
        private static readonly (double Meters, string Description)[] sizeComparisons =
        {
            (5, "about the size of a car"),
            (12, "about the size of a bus"),
            (25, "about the size of a tennis court"),
            (50, "about the size of an Olympic pool"),
            (105, "about the size of a football pitch"),
            (330, "about the height of the Eiffel Tower"),
            (830, "about the height of the Burj Khalifa"),
            (3000, "about the size of a mountain")
        };

        // picks the comparison closest in scale to the given size
        public static string DescribeSize(double meters)
        {
            if (meters <= 0)
            {
                return "unknown size";
            }

            return sizeComparisons.OrderBy(c => Math.Abs(Math.Log(c.Meters / meters))).First().Description;
        }

        // flattens NASA's feed (asteroids grouped by date) into one list sorted by date
        public static List<Asteroid> FromFeed(NeoFeed feed)
        {
            return feed.NearEarthObjects
                .SelectMany(day => day.Value.Select(neo => FromNeo(neo, day.Key)))
                .OrderBy(a => a.Date)
                .ToList();
        }

        private static Asteroid FromNeo(NearEarthObject neo, string date)
        {
            var approach = neo.CloseApproachData.FirstOrDefault() ?? new CloseApproach();

            return new Asteroid
            {
                Id = neo.Id,
                Name = neo.Name.Trim('(', ')'),             // NASA wraps many names in brackets
                Date = DateOnly.ParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture),
                DiameterMeters = (neo.EstimatedDiameter.Meters.Min + neo.EstimatedDiameter.Meters.Max) / 2,
                SpeedKmPerSecond = approach.RelativeVelocity.KilometersPerSecond,
                MissDistanceKm = approach.MissDistance.Kilometers,
                MissDistanceLunar = approach.MissDistance.Lunar,
                IsHazardous = neo.IsPotentiallyHazardous
            };
        }
    }
}
