using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Lifetime;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace hospitalmanagement
{
    abstract class Hospital
    {
        public int id { get; set; }
        public string name { get; set; }
        public Hospital(int id, string name)
        {
            this.id = id;
            this.name = name;
        }
        public void Display()
        {
            Console.WriteLine("Welcome to hospital managemnt system");
        }
        public abstract void Displaydetails();
    }
    class Patient:Hospital
    {
        public string disease;
        public double billamount;
        public Patient(int id,string name, string disease, double billamount) : base(id,name)
        {
            this.disease = disease; 
            this.billamount=billamount;
        }
        public override void Displaydetails()
        {
            Console.WriteLine("----- Patient Details -----");
            Console.WriteLine($"Patient ID: {id}");
            Console.WriteLine($"Patient Name: {name}");
            Console.WriteLine($"Disease: {disease}");
            Console.WriteLine($"Bill Amount: Rs.{billamount}");
        }

        public void PayBill(double amount)
        {
            if (amount >= billamount)
            {
                Console.WriteLine("Bill fully paid. Thank you!");
                billamount = 0;
            }
            else
            {
                billamount -= amount;
                Console.WriteLine($"Partial payment received. Remaining Balance: {billamount}");
            }
        }
    }
    class Doctor : Hospital
    {
        public string Specialization { get; set; }
        public double Salary { get; set; }

        public Doctor(int id, string name, string specialization, double salary)
            : base(id, name)
        {
            Specialization = specialization;
            Salary = salary;
        }

        public override void Displaydetails()
        {
            Console.WriteLine("----- Doctor Details -----");
            Console.WriteLine($"Doctor ID: {id}");
            Console.WriteLine($"Doctor Name: {name}");
            Console.WriteLine($"Specialization: {Specialization}");
            Console.WriteLine($"Salary: Rs.{Salary}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Hospital patient1 = new Patient(101, "Arun Kumar", "Fever", 5000);
            patient1.Display();
            patient1.Displaydetails();
            ((Patient)patient1).PayBill(2000);//it gives the remaning balance
            ((Patient)patient1).PayBill(3000);//it says bill is fully paid
            Hospital doctor1 = new Doctor(201, "Dr. Priya", "Cardiology", 150000);
            doctor1.Displaydetails();

            Console.WriteLine("\n=== End of Hospital Management Demo ===");
        }
    }

}
