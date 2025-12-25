namespace HospitalTask.Data.Entities;

public class AppointmentLog
{
    public int Id { get; set; }

    public int AppointmentId { get; set; }
    public Appoinment? Appointment { get; set; }

    public string? ActionType { get; set; }
    public DateTime ActionDate { get; set; }
}

