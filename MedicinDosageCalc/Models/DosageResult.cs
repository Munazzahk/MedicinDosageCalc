using System;
using System.Collections.Generic;
using System.Text;

namespace MedicinDosageCalc.Models
{
    public class DosageResult
    {
        public string Medication { get; set; } = string.Empty;
        public double WeightKg { get; set; }
        public int AgeYears { get; set; }
        public double DoseMg { get; set; }       // Beregnede dosis i mg
        public string? Warning { get; set; }     // Advarsel, hvis relevant (null = ingen advarsel)
    }
}
