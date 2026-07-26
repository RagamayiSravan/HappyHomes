using HappyHomes.Data.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HappyHomes.Data.Mapping
{
    public class StudentMap : EntityTypeConfiguration<Student>
    {
        public StudentMap()
        {
            ToTable("Students");

            HasKey(x => x.StudentId);

            Property(x => x.FullName).HasMaxLength(150).IsRequired();
            Property(x => x.StudentPhone).HasMaxLength(20);
            Property(x => x.Address).HasMaxLength(250);
            
        }
    }
}
