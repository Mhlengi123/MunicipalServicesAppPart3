using System;

namespace MunicipalServicesApp
{
    /// <summary>A local event or municipal announcement.</summary>
    public class Event
    {
        public int ID { get; set; }
        public string Title { get; set; }
        public DateTime Date { get; set; }
        public string Category { get; set; }
        public string Location { get; set; }
        public string Description { get; set; }

        public string ToDetailText()
        {
            string desc = string.IsNullOrWhiteSpace(Description) ? "(No description provided)" : Description;
            return Title + Environment.NewLine +
                   Date.ToString("dddd, dd MMMM yyyy") + "  |  " + Category + "  |  " + Location +
                   Environment.NewLine + Environment.NewLine + desc;
        }

        public override string ToString()
        {
            return Title + " (" + Date.ToString("dd MMM yyyy") + ")";
        }
    }
}
