using System;
using System.Collections.Generic;

namespace MunicipalServicesApp
{
    /// <summary>A citizen-reported issue (Part 1).</summary>
    public class Issue
    {
        public int Id { get; set; }
        public string Location { get; set; }
        public string Category { get; set; }
        public string Description { get; set; }
        public string AttachmentPath { get; set; }
        public DateTime ReportedOn { get; set; }
    }

    /// <summary>Simple in-memory store shared by the forms.</summary>
    internal static class AppData
    {
        public static readonly List<Issue> Issues = new List<Issue>();
    }
}
