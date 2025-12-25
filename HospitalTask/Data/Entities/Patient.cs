namespace HospitalTask.Data.Entities;

public class Patient
{
    public int Id { get; set; }
   public  string FullName { get; set; }
    public DateTime BirthDate { get; set; }
    public ICollection<Appoinment>?  Appointments { get; set; }
}
