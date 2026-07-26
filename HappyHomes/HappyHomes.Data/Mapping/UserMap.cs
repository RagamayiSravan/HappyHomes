using HappyHomes.Data.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HappyHomes.Data.Mapping
{
    public class UserMap : EntityTypeConfiguration<User>
    {
        public UserMap()
        {
            ToTable("Users");

            HasKey(x => x.UserId);

            Property(x => x.Username)
                .IsRequired()
                .HasMaxLength(50);

            Property(x => x.PasswordHash)
                .HasMaxLength(200);

            Property(x => x.Role)
                .IsRequired()
                .HasMaxLength(20);

            Property(x => x.IsActive)
                .IsRequired();

            Property(x => x.CreatedDate)
                .IsRequired();
        }
    }
}
