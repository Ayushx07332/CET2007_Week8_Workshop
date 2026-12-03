using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CET2007_Week8_Workshop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Patient> patients = new List<Patient>
{
    new Patient(101, "Ram", 4),
    new Patient(205, "Hari", 2),
    new Patient(302, "Sita", 5)
};
            Console.WriteLine("=== Patient Triage System - Exercise 1 ===");
            foreach (Patient p in patients) Console.WriteLine(p);
        }
    }
}
