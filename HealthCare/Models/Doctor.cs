namespace HealthCare.Models
{
    public class Doctor: BaseEntity
    {
        public string Name { get; set; }

        public string LicenseNumber { get; set; }

        public int SpecialityId { get; set; }

        public ICollection<Appointment> Appointments { get; set; }

    }
}
