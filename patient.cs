using System;

namespace CET2007_Week8_Workshop
{
    /// <summary>
    /// Represents a patient in the triage system.
    /// </summary>
    public class Patient : IComparable<Patient>
    {
        /// <summary>
        /// Unique patient ID.
        /// </summary>
        public int Id { get; }
        /// <summary>
        /// Patient name.
        /// </summary>
        public string Name { get; }
        /// <summary>
        /// Severity from 1  to 5.
        /// </summary>
        public int Severity { get; }

        /// <summary>
        /// Creates a new patient.
        /// </summary>
        public Patient(int id, string name, int severity)
        {
            Id = id; Name = name; Severity = severity;
        }

        /// <summary>
        /// Returns the patient as readable text.
        /// </summary>
        public override string ToString()
        {
            return $"ID: {Id}, Name: {Name}, Severity: {Severity}";
        }

        /// <summary>
        /// Compares patients by Name, ignoring case.
        /// </summary>
        public int CompareTo(Patient other)
        {
            if (other == null) return 1;
            return string.Compare(Name, other.Name, StringComparison.OrdinalIgnoreCase);
        }
    }
}