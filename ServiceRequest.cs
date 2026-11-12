using System;
using System.Collections.Generic;

namespace MunicipalServicesApp
{
    public enum RequestStatus
    {
        Submitted = 0,
        Assigned = 1,
        InProgress = 2,
        Resolved = 3
    }

    public class StatusChange
    {
        public DateTime When;
        public RequestStatus Status;
        public string Note;
    }

    /// <summary>A citizen service request with a unique identifier and a status history.</summary>
    public class ServiceRequest
    {
        public int Number { get; set; }
        public string Category { get; set; }
        public string Location { get; set; }
        public string Area { get; set; }
        public string Description { get; set; }
        public string AttachmentPath { get; set; }
        public int Priority { get; set; }
        public RequestStatus Status { get; set; }
        public DateTime SubmittedOn { get; set; }
        public List<StatusChange> History = new List<StatusChange>();

        /// <summary>Unique identifier shown to the citizen, e.g. SR-1003.</summary>
        public string Id
        {
            get { return "SR-" + Number; }
        }

        public string PriorityLabel
        {
            get
            {
                switch (Priority)
                {
                    case 1: return "1 - Critical";
                    case 2: return "2 - High";
                    case 3: return "3 - Medium";
                    default: return "4 - Low";
                }
            }
        }

        public static string StatusText(RequestStatus s)
        {
            switch (s)
            {
                case RequestStatus.Submitted: return "Submitted";
                case RequestStatus.Assigned: return "Assigned";
                case RequestStatus.InProgress: return "In Progress";
                default: return "Resolved";
            }
        }

        public void SetStatus(RequestStatus status, DateTime when, string note)
        {
            Status = status;
            StatusChange change = new StatusChange();
            change.When = when;
            change.Status = status;
            change.Note = note;
            History.Add(change);
        }

        public override string ToString()
        {
            return Id + " - " + Category + " - " + Location;
        }
    }
}
