
using HospitalTask.Data.Contexts;
using HospitalTask.Data.Entities;

AppDbContext context = new AppDbContext();

var patients = new List<Patient>
{
    new Patient { FullName = "Elvin Əliyev", BirthDate = new DateTime(2002, 5, 12) },
    new Patient { FullName = "Aysel Həsənova", BirthDate = new DateTime(1998, 8, 20) },
    new Patient { FullName = "Rəşad Məmmədov", BirthDate = new DateTime(1995, 3, 2) },
    new Patient { FullName = "Nigar Quliyeva", BirthDate = new DateTime(2000, 11, 15) },
    new Patient { FullName = "Kamran İsmayılov", BirthDate = new DateTime(1992, 1, 30) }
};

context.Patients.AddRange(patients);
context.SaveChanges();

var doctors = new List<Doctor>
{
    new Doctor { FullName = "Dr. Kamran Məmmədov" },
    new Doctor { FullName = "Dr. Rəşad Əliyev" },
    new Doctor { FullName = "Dr. Aysel Hüseynova" },
    new Doctor { FullName = "Dr. Elçin Qafarov" },
    new Doctor { FullName = "Dr. Nərmin Abdullayeva" }
};

context.Doctors.AddRange(doctors);
context.SaveChanges();


var appointments = new List<Appoinment>
{
    new Appoinment
    {
        PatientId = patients[0].Id,
        DoctorId = doctors[0].Id,
        AppointmentDate = DateTime.Now.AddDays(1),
        Status = "Pending"
    },
    new Appoinment
    {
        PatientId = patients[1].Id,
        DoctorId = doctors[1].Id,
        AppointmentDate = DateTime.Now.AddDays(2),
        Status = "Confirmed"
    },
    new Appoinment
    {
        PatientId = patients[2].Id,
        DoctorId = doctors[2].Id,
        AppointmentDate = DateTime.Now.AddDays(3),
        Status = "Cancelled"
    },
    new Appoinment
    {
        PatientId = patients[3].Id,
        DoctorId = doctors[3].Id,
        AppointmentDate = DateTime.Now.AddDays(4),
        Status = "Pending"
    },
    new Appoinment
    {
        PatientId = patients[4].Id,
        DoctorId = doctors[4].Id,
        AppointmentDate = DateTime.Now.AddDays(5),
        Status = "Confirmed"
    }
};

context.Appointments.AddRange(appointments);
context.SaveChanges();

