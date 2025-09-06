using EFCore03.Context;
using EFCore03.Models;
using Microsoft.EntityFrameworkCore;

namespace EFCore03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //using AppDbContext contxt = new AppDbContext();


            //    var departments = new List<Department>()
            //    { 
            //    new Department() {Name = "HR" },
            //    new Department() {Name = "PR" },
            //    new Department() {Name = "IT" },
            //    };

            //    var employees = new List<Employee>()
            //    {

            //    new Employee () { Name = "Ahmed Ali", Addeess="Cairo",Age=29,Salary=12000,DeptId=100},
            //    new Employee () { Name = "omar  Ali", Addeess="Giza",Age=32,Salary=15000,DeptId=100},
            //    new Employee () { Name = "mohamed Ali", Addeess="Cairo",Age=29,Salary=12000,DeptId=100},
            //    new Employee () { Name = "mona Ali", Addeess="Nasr City ",Age=30,Salary=17000,DeptId=200},
            //    new Employee () { Name = "Ahmed Khaled", Addeess="Cairo",Age=29,Salary=12000,DeptId=100},
            //    new Employee () { Name = "mareim ahmed ", Addeess="Alex",Age=29,Salary=9000,DeptId=200},
            //    new Employee () { Name = "Maha ahmed ", Addeess="Alex",Age=25,Salary=14000,DeptId=300},




            //    };
            //    contxt.Departments.AddRange(departments);
            //    contxt.Employees.AddRange(employees);
            //    contxt.SaveChanges();


            //var employee=  contxt.Employees.FirstOrDefault(E => E.Id == 10);

            //Console.WriteLine(employee?.Id ?? 0);
            //Console.WriteLine(employee?.Name ?? "NA");
            //Console.WriteLine(employee?.Salary?? 0.0F);
            //Console.WriteLine(employee?.Addeess ?? "NA");
            //Console.WriteLine(employee?.HiringDate ?? DateTime.Now );
            //Console.WriteLine(employee?.DeptId ?? 0);
            //Console.WriteLine(employee?.WorkFor?.Name ?? "NA" );

            //var departments = contxt.Departments.FirstOrDefault(D => D.Id == 100);

            //Console.WriteLine(departments.Name);

            //foreach(var item in departments.Employees )
            //{
            //    Console.WriteLine(item.Name);
            //}


            //EF Core Loading Navigational Property 
            // 1.Explicit Loading
            //2.Eager Loading
            //3.Lazy Loading





            #region 1.Explicit Loading

            ////1.Explicit Loading
            //var employee = contxt.Employees.FirstOrDefault(E => E.Id == 10);
            ////contxt.Entry(employee).Reference("WorkFor").Load(); // Explicit Loading
            ////contxt.Entry(employee).Reference(nameof(Employee.WorkFor)).Load(); // Explicit Loading
            //contxt.Entry(employee).Reference(E=>E.WorkFor).Load(); // Explicit Loading
            //Console.WriteLine(employee?.Id ?? 0);
            //Console.WriteLine(employee?.Name ?? "NA");
            //Console.WriteLine(employee?.Salary ?? 0.0F);
            //Console.WriteLine(employee?.Addeess ?? "NA");
            //Console.WriteLine(employee?.HiringDate ?? DateTime.Now);
            //Console.WriteLine(employee?.DeptId ?? 0);
            //Console.WriteLine(employee?.WorkFor?.Name ?? "NA");

            //var departments = contxt.Departments.FirstOrDefault(D => D.Id == 100);

            //contxt.Entry(departments).Collection(D => D.Employees).Load(); // Explicit Loading




            //Console.WriteLine(departments.Name);

            //foreach (var item in departments.Employees)
            //{
            //    Console.WriteLine(item.Name); 
            //}


            #endregion

            #region 2.Eager Loading

            //2.Eager Loading

            //var employee = contxt.Employees.FirstOrDefault(E => E.Id == 10);

            //Console.WriteLine(employee?.Id ?? 0);
            //Console.WriteLine(employee?.Name ?? "NA");
            //Console.WriteLine(employee?.Salary ?? 0.0F);
            //Console.WriteLine(employee?.Addeess ?? "NA");
            //Console.WriteLine(employee?.HiringDate ?? DateTime.Now);
            //Console.WriteLine(employee?.DeptId ?? 0);
            //Console.WriteLine(employee?.WorkFor?.Name ?? "NA");





            //var departments = contxt.Departments.Include(D => D.Employees).FirstOrDefault(D => D.Id == 100);

            //Console.WriteLine(departments.Name);

            //foreach (var item in departments.Employees)
            //{
            //    Console.WriteLine(item.Name);
            //}

            #endregion
            #region 3.Lazy Loading

            //3.Lazy Loading
            //3,1 Install Microsoft.EntityFrameworkCore.Proxies
            //3.2  update OnConfiguring() , UseLazyLoadingProxies()
            //3.3 Make ALl Entity  Public
            //3.4 Make Navigational Property Virtual 
            #endregion


            #region Join Opertator - Join

            ////Join Opertator -Join
            ////  using AppDbContext contxt = new AppDbContext();



            ////var result = contxt.Employees.Join(contxt.Departments, E => E.DeptId, D => D.Id, (E, D) => new

            //////{
            ////    EmpID = E.Id,
            ////    EmpName = E.Name,
            ////    DeptID = D.Id,
            ////    DeptName = D.Name
            ////}
            ////  );

            ////foreach (var item in result)
            ////{
            ////    Console.WriteLine($"EmpID : {item.EmpID} , EmpName : {item.EmpName} , DeptID : {item.DeptID} , DeptName : {item.DeptName}");
            ////}


            #endregion


            //Tracking VS NoTracking



            //using AppDbContext contxt = new AppDbContext();
            //var result = contxt.Employees.FirstOrDefault(E=>E.Id == 10);
            //Console.WriteLine( contxt.Entry(result).State  );//
            //Console.WriteLine(result);

            #region Local Vs Remote

            //Local Vs Remote
            //using AppDbContext contxt = new AppDbContext();


            //Remotly
            //contxt.Employees.Any();
            //contxt.Employees.Any();
            //contxt.Employees.Any();
            //contxt.Employees.Any();
            //contxt.Employees.Any();
            //contxt.Employees.Any();
            //contxt.Employees.Any();
            //contxt.Employees.Any();
            //contxt.Employees.Any();
            //contxt.Employees.Any();
            //contxt.Employees.Any();
            //contxt.Employees.Any();
            //contxt.Employees.Any();
            //contxt.Employees.Load(); //Fill The Local Cache

            //contxt.Employees.Any();
            //contxt.Employees.Any();
            //contxt.Employees.Any();
            //contxt.Employees.Any();
            //contxt.Employees.Any();
            //contxt.Employees.Any();
            //contxt.Employees.Any();
            //contxt.Employees.Any();
            //contxt.Employees.Any();
            //contxt.Employees.Any();
            //contxt.Employees.Any();
            //contxt.Employees.Any();
            //contxt.Employees.Any();





            #endregion


        }
    }
}  
