Hospital Management System



**How to Run**



-Requirements

1. .NET 8 SDK

2. Visual Studio 2022



-Build \& Run



1. Open the solution / project

2. Make sure the Database folder exists at the project root with admins.txt, doctors.txt, patients.txt, appointments.txt

3. Run program.cs



-Sample Login Accounts



Patient 1 (Doctor and Appointment assigned)

ID : 1000001

PW : pass1



Patient 2 (Doctor and Appointment not assigned)

ID : 1000002

PW : pass2



Doctor 1 (Patient and Appointment assigned)

ID : 2000001

PW : doctor1



Doctor 2 (Patient and Appointment not assigned)

ID : 2000002

PW : doctor2



Admin

ID : 3000001

PW : adminpw



**-------------------------------------------------**



**Feature Overview**



-Menus



Patient

1. View my details
2. View my assigned doctor (if none, pick from first appointment)
3. View my appointments
4. Book appointment (optional notes)



Doctor

1. View my details
2. View my patients
3. View my appointments
4. Check Particular Patient by ID
5. List appointments



Admin

1. List All Doctors
2. Check Doctor Details
3. List All Patients
4. Check Patient Details
5. Add Doctor
6. Add Patient
7. G)Force GC (trigger garbage collection)



-Data File Formats



patients.txt

Id|FirstName|LastName|Email|Password|Phone|StreetNo|Street|City|State|MyDoctorId (this can be empty if doctor is not assigned)



doctors.txt

Id|FirstName|LastName|Email|Password|Phone|StreetNo|Street|City|State



admins.txt

Id|FirstName|LastName|Email|Password



assignments.txt

Id|DoctorId|DoctorFullName|PatientId|PatientFullName|Notes (optional)



-Assignment Requirements

1. Inheritance : User --> Patient, Doctor, Admin

2. Method Overriding : ToString() overridden in derived models

3. Method Overloading : IdGenerator.NewUserId() / NewUserId(HashSet<int>), IdGenerator.NewAppointmentId() / NewAppointmentId(HashSet<int>)

4. Constructors : AuthService/PatientService/DoctorService/AdminService(string dataDir)

5. Extension Method : ToDisplaySummary(this Doctor/Patient)

6. Garbage Collection : G) Force GC menu item prints memory before and after.

7. Anonymous methods : PatientService.GetMyAppointments: Where(a => a.PatientId == patientId), PatientService.GetMyDoctor: FirstOrDefault(d => d.Id == me.MyDoctorId.Value), PatientService.EnsureMyDoctorInteractive: OrderBy(d => d.FullName)

8. Generics : List<Doctor>, List<Appointment>, IEnumerable<T>, HashSet<int> for generic collections, ConsoleHelpers.PrintOrEmpty<T>(...).IdGenerator.NewUserId(HashSet<int>) / NewAppointmentId(HashSet<int>) use generic HashSet<int> for generic utility method.

9. Delegates : LINQ lambdas compile to delegate types - Func<Appointment, bool>, Func<Doctor, object>. Method-group conversions passed as delegates - Select(LineParsers.ParseDoctor), Select(LineParsers.ParsePatient). Explicit delegate parameter: ConsoleHelpers.PrintOrEmpty<T>(..., Func<T, string>? format) accepts a Func<T,string> formatter.



-Notes

1. Path: dataDir = Path.Combine(AppContext.BaseDirectory, @"..\\..\\..\\Database") in Program.cs

2. File I/O: FileManager.AppendLine ensures a trailing newline when saving.

3. ID Generation: IdGenerator uses random IDs with collision checks (HashSet).

4. Booking \& Assigned Doctor: If MyDoctorId is empty, the patient picks a doctor and gets registered. Appointment rows use the format shown above.

