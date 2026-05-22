using MedicinDosageCalc.Services;

namespace MedicinDosageCalc.Test
{
    public class DosageCalculatorServiceTests
    {
        // Lavet én instans af servicen som alle test genbruger
        private readonly DosageCalculatorService _service = new();

        // ÆKVIVALENSPARTITIONERING (EP) — Gyldige klasser
        // Tester én repræsentant fra hver gyldig inputklasse

        [Theory]
        [InlineData("Paracetamol", 20, 10, 300)]   // Barn, 20kg - 300mg (ikke capped)
        [InlineData("Paracetamol", 70, 30, 1000)]  // Voksen, 70kg - 1050mg - capped til 1000
        [InlineData("Ibuprofen", 15, 8, 150)]   // Barn, 15kg - 150mg (ikke capped)
        [InlineData("Ibuprofen", 50, 25, 400)]   // Voksen, 50kg - 500mg - capped til 400
        [InlineData("Amoxicillin", 20, 20, 500)]   // Voksen, 20kg - 500mg (ikke capped)
        [InlineData("Amoxicillin", 40, 20, 875)]   // Voksen, 40kg - 1000mg - capped til 875

        public void CalculateDose_ValidInput_ReturnsCorrectDose(
            string medication, double weight, int age, double expectedDose)
        {
            var result = _service.CalculateDose(medication, weight, age);
            Assert.Equal(expectedDose, result.DoseMg);
        }

        // GRÆNSEVÆRDIANALYSE (BVA) — Aldersgrænse ved 12 år
        // Grænse: 11 år = barn (max 500mg), 12 år = voksen (max 1000mg)
        // Test: 50kg Paracetamol → rawDose = 750mg

        [Fact]
        public void CalculateDose_Paracetamol_Age11_ChildMaxApplied()
        {
            // 50kg * 15 = 750mg, men barn-max er 500mg - skal blive 500
            var result = _service.CalculateDose("Paracetamol", 50, 11);
            Assert.Equal(500, result.DoseMg);
        }

        [Fact]
        public void CalculateDose_Paracetamol_Age12_AdultMaxApplied()
        {
            // 50kg * 15 = 750mg, voksen-max er 1000mg - skal blive 750 (ikke capped)
            var result = _service.CalculateDose("Paracetamol", 50, 12);
            Assert.Equal(750, result.DoseMg);
        }

        // GRÆNSEVÆRDIANALYSE (BVA) — Vægtgrænse for Paracetamol (barn)
        // Max 500mg / 15 mg pr kg = 33.33 kg 
        // Under: ikke capped. Over: capped til 500mg

        [Fact]
        public void CalculateDose_Paracetamol_Child_WeightJustBelowCap_NotCapped()
        {
            // 33kg * 15 = 495mg < 500 - ikke capped, ingen advarsel
            var result = _service.CalculateDose("Paracetamol", 33, 10);
            Assert.Equal(495, result.DoseMg);
            Assert.Null(result.Warning);
        }

        [Fact]
        public void CalculateDose_Paracetamol_Child_WeightJustAboveCap_CappedWithWarning()
        {
            // 34kg * 15 = 510mg > 500 - capped til 500, advarsel skal vises
            var result = _service.CalculateDose("Paracetamol", 34, 10);
            Assert.Equal(500, result.DoseMg);
            Assert.NotNull(result.Warning);
        }

        // ÆKVIVALENSPARTITIONERING (EP) — Ugyldige klasser

        [Fact]
        public void CalculateDose_ZeroWeight_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                _service.CalculateDose("Paracetamol", 0, 25));
        }

        [Fact]
        public void CalculateDose_NegativeWeight_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                _service.CalculateDose("Paracetamol", -5, 25));
        }

        [Fact]
        public void CalculateDose_NegativeAge_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                _service.CalculateDose("Paracetamol", 70, -1));
        }

        [Fact]
        public void CalculateDose_UnknownMedication_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                _service.CalculateDose("Aspirin", 70, 30));
        }

        [Fact]
        public void CalculateDose_EmptyMedication_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() =>
                _service.CalculateDose("", 70, 30));
        }

        // WARNING TESTS

        [Fact]
        public void CalculateDose_InfantUnder2_WarningIncluded()
        {
            // Spædbørn under 2 år skal altid give en warning
            var result = _service.CalculateDose("Paracetamol", 10, 1);
            Assert.NotNull(result.Warning);
            Assert.Contains("under 2", result.Warning);
        }

        [Fact]
        public void CalculateDose_NormalAdultNormalDose_NoWarning()
        {
            // Voksen med lav nok dosis - ingen warning
            var result = _service.CalculateDose("Paracetamol", 20, 30);
            Assert.Null(result.Warning);
        }

        [Fact]
        public void CalculateDose_ResultContainsCorrectMetadata()
        {
            // Kontroller at DosageResult indeholder de rigtige felter udover dosis og warning
            var result = _service.CalculateDose("Ibuprofen", 30, 15);
            Assert.Equal("Ibuprofen", result.Medication);
            Assert.Equal(30, result.WeightKg);
            Assert.Equal(15, result.AgeYears);
        }
    }
}