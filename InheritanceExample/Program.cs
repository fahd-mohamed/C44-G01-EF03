using InheritanceExample.Context;
using InheritanceExample.Models;

namespace InheritanceExample
{
    internal class Program
    {
        static void Main()
        {
            //3 Ways To Generate Schema 
            //1. TPC : Table Per  Class
            //2. TPH : Table Per Hierarchy
            //3. TPCC : Table Per Concrete Class
            using AppDbContext Context = new AppDbContext();

            ////FullTimeEmployee fullTime = new FullTimeEmployee()
            ////{
            ////    Name = "Ahmed Ali",
            ////    Address = "Cairo",
            ////    Salary = 15000,
            ////    Email = "Ahmedali@gmail.com"
            ////};
            //FullTimeEmployee fullTime2 = new FullTimeEmployee()
            //{
            //    Name = "Ahmed Khaled",
            //    Address = "Alex",
            //    Salary = 12000,
            //    Email = "AhmedKhaled@gmail.com"

            //};
            //FullTimeEmployee fullTime3 = new FullTimeEmployee()
            //{
            //    Name = "Maraim Ali",
            //    Address = "Giza",
            //    Salary = 12000,
            //    Email = "AhmedKhaled@gmail.com"

            //};

            //PartTimeEmployee partTime = new PartTimeEmployee()
            //{
            //    Name = "Sara Ali",
            //    Address = "Cairo",
            //    HourRate = 100,
            //    NumberOfHours = 160,
            //    Email = "AhmedKhaled@gmail.com"
            //};
            //PartTimeEmployee partTime1 = new PartTimeEmployee()
            //{
            //    Name = "mo Ali",
            //    Address = "Cairo",
            //    HourRate = 90,
            //    NumberOfHours = 120,
            //    Email = "mo@gmail.com"
            //};

            //PartTimeEmployee partTime2 = new PartTimeEmployee()
            //{
            //    Name = "Laila Ali",
            //    Address = "Cairo",
            //    HourRate = 90,
            //    NumberOfHours = 120,
            //    Email = "laila@gmail.com"
            //                };

            //Context.PartTimeEmployees.Add(partTime);
            //Context.PartTimeEmployees.Add(partTime1);
            //Context.PartTimeEmployees.Add(partTime2);

            //Context.SaveChanges(); //Remotly
           
        }
    }
}

