using HospitalManagementSystem.Services;
using HospitalManagementSystem.Models;
using HospitalManagementSystem.Utils;
using System.IO;

namespace HospitalManagementSystem
{
    internal class Program
    {
        static void Main()
        {
           
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            var dataDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, @"..\..\..\Database"));
            Directory.CreateDirectory(dataDir);

            var auth = new AuthService(dataDir);
            var pSvc = new PatientService(dataDir);
            var dSvc = new DoctorService(dataDir);
            var aSvc = new AdminService(dataDir);

            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Hospital Management System ===");
                Console.Write("ID: ");
                if (!int.TryParse(Console.ReadLine(), out var id))
                {
                    ConsoleHelpers.Pause("Invalid ID.");
                    continue;
                }

                Console.Write("Password: ");
                var pw = ConsoleHelpers.ReadPasswordMasked();
                var user = auth.Login(id, pw);
                if (user is null)
                {
                    ConsoleHelpers.Pause("\nLogin failed. Try again.");
                    continue;
                }

                switch (user)
                {
                    case Patient p: PatientMenu(p, pSvc); break;
                    case Doctor d: DoctorMenu(d, dSvc); break;
                    case Admin a: AdminMenu(a, aSvc); break;
                    default:
                        ConsoleHelpers.Pause("Unknown user type.");
                        break;
                }
            }
        }

        // ===== Patient Menu =====
        static void PatientMenu(Patient me, PatientService svc)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Patient Menu ===");
                Console.WriteLine("1) List My Details");
                Console.WriteLine("2) List My Doctor Details");
                Console.WriteLine("3) List All My Appointments");
                Console.WriteLine("4) Book Appointment (with my doctor)");
                Console.WriteLine("L) Logout");
                Console.WriteLine("E) Exit");
                Console.Write("Select: ");
                var key = Console.ReadKey(true).Key;

                switch (key)
                {
                    case ConsoleKey.D1 or ConsoleKey.NumPad1:
                        Console.Clear();
                        Console.WriteLine("--- My Details ---");
                        Console.WriteLine(me);
                        ConsoleHelpers.Pause("");
                        break;

                    case ConsoleKey.D2 or ConsoleKey.NumPad2:
                        Console.Clear();
                        Console.WriteLine("--- My Doctor ---");
                        var doc = svc.GetMyDoctor(me.Id);
                        Console.WriteLine(doc is null ? "Not registered to a doctor." : doc.ToSummaryString());
                        ConsoleHelpers.Pause("");
                        break;

                    case ConsoleKey.D3 or ConsoleKey.NumPad3:
                        Console.Clear();
                        Console.WriteLine("--- My Appointments ---");
                        ConsoleHelpers.PrintOrEmpty(svc.GetMyAppointments(me.Id), "No Appointment is made.");
                        ConsoleHelpers.Pause("");
                        break;

                    case ConsoleKey.D4 or ConsoleKey.NumPad4:
                        Console.Clear();
                        Console.WriteLine("--- Book Appointment ---");
                        var appt = svc.BookAppointmentInteractive(me.Id);
                        if (appt is not null)
                        {
                            me.MyDoctorId = appt.DoctorId;
                        }
                        ConsoleHelpers.Pause("");
                        break;

                    case ConsoleKey.L:
                        return;

                    case ConsoleKey.E:
                        Environment.Exit(0);
                        return;
                }
            }
        }

        // ===== Doctor Menu =====
        static void DoctorMenu(Doctor me, DoctorService svc)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Doctor Menu ===");
                Console.WriteLine("1) List My Details");
                Console.WriteLine("2) List Patients");
                Console.WriteLine("3) List Appointments");
                Console.WriteLine("4) Check Particular Patient by ID");
                Console.WriteLine("5) List Appointments");
                Console.WriteLine("L) Logout");
                Console.WriteLine("E) Exit");
                Console.Write("Select: ");
                var key = Console.ReadKey(true).Key;

                switch (key)
                {
                    case ConsoleKey.D1 or ConsoleKey.NumPad1:
                        Console.Clear();
                        Console.WriteLine("--- My Details ---");
                        Console.WriteLine(svc.GetMyDetails(me.Id));
                        ConsoleHelpers.Pause("");
                        break;

                    case ConsoleKey.D2 or ConsoleKey.NumPad2:
                        Console.Clear();
                        Console.WriteLine("--- My Patients ---");
                        ConsoleHelpers.PrintOrEmpty(svc.GetMyPatients(me.Id), "No patients assigned.");
                        ConsoleHelpers.Pause("");
                        break;

                    case ConsoleKey.D3 or ConsoleKey.NumPad3:
                        Console.Clear();
                        Console.WriteLine("--- My Appointments ---");
                        ConsoleHelpers.PrintOrEmpty(svc.GetAllMyAppointments(me.Id), "No appointments found.");
                        ConsoleHelpers.Pause("");
                        break;

                    case ConsoleKey.D4 or ConsoleKey.NumPad4:
                        Console.Clear();
                        Console.Write("Patient ID: ");
                        if (int.TryParse(Console.ReadLine(), out var pid))
                        {
                            var p = svc.CheckPatient(me.Id, pid);
                            Console.WriteLine(p is null ? "Not found." : p.ToString());
                        }
                        else Console.WriteLine("Invalid ID.");
                        ConsoleHelpers.Pause("");
                        break;

                    case ConsoleKey.D5 or ConsoleKey.NumPad5:
                        Console.Clear();
                        Console.WriteLine("--- My Appointments ---");
                        ConsoleHelpers.PrintOrEmpty(svc.GetAllMyAppointments(me.Id),"No appointments found.");
                        ConsoleHelpers.Pause("");
                        break;

                    case ConsoleKey.L:
                        return;

                    case ConsoleKey.E:
                        Environment.Exit(0);
                        return;
                }
            }
        }

        // ===== Admin Menu =====
        static void AdminMenu(Admin me, AdminService svc)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== Admin Menu ===");
                Console.WriteLine("1) List All Doctors");
                Console.WriteLine("2) Check Doctor Details");
                Console.WriteLine("3) List All Patients");
                Console.WriteLine("4) Check Patient Details");
                Console.WriteLine("5) Add Doctor");
                Console.WriteLine("6) Add Patient");
                Console.WriteLine("L) Logout");
                Console.WriteLine("E) Exit");
                Console.WriteLine("G) Force GC");
                Console.Write("Select: ");
                var key = Console.ReadKey(true).Key;

                switch (key)
                {
                    case ConsoleKey.D1 or ConsoleKey.NumPad1:
                        Console.Clear();
                        Console.WriteLine("--- Doctors ---");
                        foreach (var d in svc.ListAllDoctors()) Console.WriteLine(d.ToDisplaySummary());
                        ConsoleHelpers.Pause("");
                        break;

                    case ConsoleKey.D2 or ConsoleKey.NumPad2:
                        Console.Clear();
                        Console.Write("Doctor ID: ");
                        if (int.TryParse(Console.ReadLine(), out var did))
                        {
                            var doc = svc.GetDoctorDetails(did);
                            Console.WriteLine(doc?.ToString() ?? "Not found.");
                        }
                        else Console.WriteLine("Invalid ID.");
                        ConsoleHelpers.Pause("");
                        break;

                    case ConsoleKey.D3 or ConsoleKey.NumPad3:
                        Console.Clear();
                        Console.WriteLine("--- Patients ---");
                        foreach (var p in svc.ListAllPatients()) Console.WriteLine(p.ToDisplaySummary());
                        ConsoleHelpers.Pause("");
                        break;

                    case ConsoleKey.D4 or ConsoleKey.NumPad4:
                        Console.Clear();
                        Console.Write("Patient ID: ");
                        if (int.TryParse(Console.ReadLine(), out var pid))
                        {
                            var pat = svc.GetPatientDetails(pid);
                            Console.WriteLine(pat?.ToString() ?? "Not found.");
                        }
                        else Console.WriteLine("Invalid ID.");
                        ConsoleHelpers.Pause("");
                        break;

                    case ConsoleKey.D5 or ConsoleKey.NumPad5:
                        Console.Clear();
                        Console.WriteLine("--- Add Doctor ---");
                        var nd = new Doctor();
                        Console.Write("First Name: "); nd.FirstName = Console.ReadLine() ?? "";
                        Console.Write("Last Name: "); nd.LastName = Console.ReadLine() ?? "";
                        Console.Write("Email: "); nd.Email = Console.ReadLine() ?? "";
                        Console.Write("Password: "); nd.Password = Console.ReadLine() ?? "";
                        Console.Write("Phone: "); nd.Phone = Console.ReadLine();
                        Console.Write("StreetNo: "); nd.StreetNo = Console.ReadLine();
                        Console.Write("Street: "); nd.Street = Console.ReadLine();
                        Console.Write("City: "); nd.City = Console.ReadLine();
                        Console.Write("State: "); nd.State = Console.ReadLine();
                        svc.AddDoctor(nd);
                        Console.WriteLine("Doctor added.");
                        ConsoleHelpers.Pause("");
                        break;

                    case ConsoleKey.D6 or ConsoleKey.NumPad6:
                        Console.Clear();
                        Console.WriteLine("--- Add Patient ---");
                        var np = new Patient();
                        Console.Write("First Name: "); np.FirstName = Console.ReadLine() ?? "";
                        Console.Write("Last Name: "); np.LastName = Console.ReadLine() ?? "";
                        Console.Write("Email: "); np.Email = Console.ReadLine() ?? "";
                        Console.Write("Password: "); np.Password = Console.ReadLine() ?? "";
                        Console.Write("Phone: "); np.Phone = Console.ReadLine();
                        Console.Write("StreetNo: "); np.StreetNo = Console.ReadLine();
                        Console.Write("Street: "); np.Street = Console.ReadLine();
                        Console.Write("City: "); np.City = Console.ReadLine();
                        Console.Write("State: "); np.State = Console.ReadLine();
                        Console.Write("MyDoctorId (optional): ");
                        if (int.TryParse(Console.ReadLine(), out var md)) np.MyDoctorId = md;
                        svc.AddPatient(np);
                        Console.WriteLine("Patient added.");
                        ConsoleHelpers.Pause("");
                        break;

                    case ConsoleKey.L:
                        return;

                    case ConsoleKey.E:
                        Environment.Exit(0);
                        return;

                    case ConsoleKey.G:
                        ConsoleHelpers.Pause(GCHelpers.ForceCollectAndFormat());
                        break;
                }
            }
        }
    }
}

