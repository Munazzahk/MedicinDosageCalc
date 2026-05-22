using MedicinDosageCalc.Models;

namespace MedicinDosageCalc.Services
{
    public class DosageCalculatorService
    {
        // Dictionary: hvilken medicin giver hvor mange mg pr. kg kropsvægt
        private static readonly Dictionary<string, double> MgPerKg = new()
        {
            { "Paracetamol", 15 },
            { "Ibuprofen",   10 },
            { "Amoxicillin", 25 }
        };

        public DosageResult CalculateDose(string medication, double weightKg, int ageYears)
        {
            // Validering af input
            if (string.IsNullOrWhiteSpace(medication))
                throw new ArgumentException("Medication name cannot be empty.");

            if (weightKg <= 0)
                throw new ArgumentException("Weight must be greater than 0.");

            if (ageYears < 0)
                throw new ArgumentException("Age cannot be negative.");

            if (!MgPerKg.ContainsKey(medication))
                throw new ArgumentException($"Unknown medication: {medication}. Valid options: Paracetamol, Ibuprofen, Amoxicillin.");

            // Beregn rå dosis
            // Fx: 20 kg patient med Paracetamol → 20 * 15 = 300 mg
            double rawDose = MgPerKg[medication] * weightKg;

            // Find max-dosis baseret på alder
            double maxDose = GetMaxDose(medication, ageYears);

            // Brug den laveste af rå dosis og max dosis
            double finalDose = Math.Min(rawDose, maxDose);
            bool wasCapped = rawDose > maxDose; // True hvis man må sænke dosis for at overholde max-dosis

            // Byg advarsel hvis relevant
            string? warning = BuildWarning(wasCapped, maxDose, ageYears);

            return new DosageResult
            {
                Medication = medication,
                WeightKg = weightKg,
                AgeYears = ageYears,
                DoseMg = finalDose,
                Warning = warning
            };
        }

        // Max-dosis regel baseret på medicin og alder
        private static double GetMaxDose(string medication, int ageYears)
        {
            return medication switch
            {
                "Paracetamol" => ageYears < 12 ? 500 : 1000,
                "Ibuprofen" => ageYears < 12 ? 200 : 400,
                "Amoxicillin" => 875,   // Samme for alle aldre
                _ => double.MaxValue
            };
        }

        // Bygger samlet advarsel string - null hvis ingen advarsler
        private static string? BuildWarning(bool wasCapped, double maxDose, int ageYears)
        {
            var warnings = new List<string>();

            if (wasCapped)
                warnings.Add($"Dose capped at maximum of {maxDose} mg.");

            if (ageYears < 2)
                warnings.Add("Consult a doctor before giving medication to children under 2 years.");

            return warnings.Count > 0 ? string.Join(" ", warnings) : null;
        }
    }
}