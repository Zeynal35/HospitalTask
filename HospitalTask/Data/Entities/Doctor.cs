namespace HospitalTask.Data.Entities;

public class Doctor
{
    public int Id { get; set; }
    public string? FullName { get; set; }
    public ICollection<Appoinment>? Appointments { get; set; }

}