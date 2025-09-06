using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore03.Models
{
    public class Employee
    {

        public int Id { get; set; }
        public String Name { get; set; }
        public Double Salary { get; set; }
        public int? Age { get; set; }
        public String Addeess { get; set; }
        public DateTime HiringDate { get; set; } = DateTime.UtcNow;


        public int DeptId { get; set; }
        public Department WorkFor { get; set; }


    }
}
