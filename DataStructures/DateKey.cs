using System;

namespace MunicipalServicesApp.DataStructures
{
    /// <summary>Composite key (date, request number) so two requests on the same moment never collide.</summary>
    public struct DateKey : IComparable<DateKey>
    {
        public readonly DateTime When;
        public readonly int Number;

        public DateKey(DateTime when, int number)
        {
            When = when;
            Number = number;
        }

        public int CompareTo(DateKey other)
        {
            int c = When.CompareTo(other.When);
            return c != 0 ? c : Number.CompareTo(other.Number);
        }
    }
}
