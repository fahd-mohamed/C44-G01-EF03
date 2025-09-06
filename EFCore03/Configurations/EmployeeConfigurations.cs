using EFCore03.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore03.Configurations
{
    internal class EmployeeConfigurations : IEntityTypeConfiguration<Employee>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<Employee> builder)
        {
           builder.Property(E => E.Id).UseIdentityColumn(10, 10);

            builder.Property(E => E.Name)
                    .HasColumnName("EmpName")
                    .HasColumnType("varchar")
                    .HasMaxLength(100);

            builder.Property(E => E.Salary)
                .HasColumnType("money");

            builder.Property(E => E.Addeess)
                .HasColumnType("varchar")
                .HasMaxLength(50);

           builder.HasOne(E => E.WorkFor)
                  .WithMany(D => D.Employees)
                  .HasForeignKey(E => E.DeptId);
        }
    }
}
