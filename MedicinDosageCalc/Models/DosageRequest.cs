using System;
using System.Collections.Generic;
using System.Text;

namespace MedicinDosageCalc.Models
{
    public class DosageRequest
    {
        public string Medication { get; set; } = string.Empty;
        public double WeightKg { get; set; }
        public int AgeYears { get; set; }
    }
}
