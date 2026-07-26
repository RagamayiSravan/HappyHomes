using HappyHomes.Data.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HappyHomes.Data.Mapping
{
    public class PaymentMap : EntityTypeConfiguration<Payment>
    {
        public PaymentMap()
        {
            ToTable("Payments");

            HasKey(x => x.PaymentId);

            Property(x => x.StudentId).IsRequired();
            Property(x => x.PaymentMonth).IsRequired();
            Property(x => x.PaymentYear).IsRequired();
            Property(x => x.Amount).IsRequired().HasPrecision(18, 2);
            Property(x => x.PaymentDate).IsRequired();
            Property(x => x.PaymentMode).HasMaxLength(50);
            Property(x => x.PaymentStatus).HasMaxLength(50);
            Property(x => x.CreatedDate).IsRequired();

        }
    }
}
