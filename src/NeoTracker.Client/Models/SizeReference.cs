using System.Globalization;

namespace NeoTracker.Client.Models
{
    // landmark to compare sizes with
    public class SizeReference
    {
        public string Name { get; }
        public string Label { get; }
        public double WidthMeters { get; }
        public double HeightMeters { get; }
        public string ImageFile { get; }

        public SizeReference(string name, string label, double width, double height, string imageFile)
        {
            Name = name;
            Label = label;
            WidthMeters = width;
            HeightMeters = height;
            ImageFile = imageFile;
        }

        // Size ratio calc for the asteroid picked
        public string Describe(double meters)
        {
            double ratio = meters / HeightMeters;

            if (ratio >= 0.85 && ratio <= 1.2)
            {
                return $"about the height of {Name}";
            }

            if (ratio < 0.5)
            {
                return $"about 1/{Format(1 / ratio, "N0")} of the height of {Name}";
            }

            return $"about {Format(ratio, ratio < 10 ? "0.#" : "N0")} × the height of {Name}";
        }

        // the ref closest in scale
        public static SizeReference ClosestTo(double meters, IEnumerable<SizeReference>? candidates = null)
        {
            return (candidates ?? All).OrderBy(r => Math.Abs(Math.Log(r.HeightMeters / meters))).FirstOrDefault() ?? All[0];
        }

        private static string Format(double value, string format) => value.ToString(format, CultureInfo.InvariantCulture);

        // width set from image proportions
        public static readonly List<SizeReference> All = new()
        {
            new("the Eiffel Tower", "Eiffel Tower", 126, 330, "images/eiffel.svg"),
            new("the Burj Khalifa", "Burj Khalifa", 202, 830, "images/burj.svg"),
            new("Carrauntoohil", "Carrauntoohil", 773, 1039, "images/mountain.svg")
        };
    }
}
