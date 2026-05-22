using System;
using System.Collections.Generic;
using System.Text;

namespace MedicinDosageCalc.Entities
{
    public class Medicin
    {
        public required string Name { get; set; }
        public double MgPerKg { get; set; }
        public double MaxDoseMg { get; set; }
    }
}
