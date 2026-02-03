namespace HealthCare.Models
{
    public class ClinicalHistory: BaseEntity
    {
        public int PatientId { get; set; } 
        public Patient Patient { get; set; }

        public string? BloodType { get; set; }

        public string? Allergies { get; set; }

        public string? MedicalConditions { get; set; }

        public string? FamilyMedicalHistory { get; set; }

        public string? Observations { get; set; }



    }
}
