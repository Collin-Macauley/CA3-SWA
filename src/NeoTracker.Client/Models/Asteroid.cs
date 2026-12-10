using System.Globalization;

namespace NeoTracker.Client.Models
{
    // one asteroid for the table
    public class Asteroid
    {
        public string Id { get; set; } = "";
        public string Name { get; set; } = "";
        public DateOnly Date { get; set; }
        public double DiameterMeters { get; set; } // average of min and max
        public double SpeedKmPerSecond { get; set; }
        public double MissDistanceKm { get; set; }
        public double MissDistanceLunar { get; set; }
        public bool IsHazardous { get; set; }

        // size compared to a landmark
        public string SizeComparison => DiameterMeters > 0
            ? SizeReference.ClosestTo(DiameterMeters).Describe(DiameterMeters)
            : "unknown size";

        // flatten the feed into one list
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
                Name = neo.Name.Trim('(', ')'), // remove brackets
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
