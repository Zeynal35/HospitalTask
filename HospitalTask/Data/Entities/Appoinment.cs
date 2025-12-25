namespace HospitalTask.Data.Entities
{
    public class Appoinment
    {
        public int Id { get; set; }

        public int PatientId { get; set; }
        public Patient? Patient { get; set; }

        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        public DateTime AppointmentDate { get; set; }
        public string? Status { get; set; }

        public ICollection<AppointmentLog>? AppointmentLogs { get; set; }
    }
}