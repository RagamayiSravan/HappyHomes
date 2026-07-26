using HappyHomes.Data.Entities;
using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HappyHomes.Data.Mapping
{
    public class RoomMap : EntityTypeConfiguration<Room>
    {
        public RoomMap()
        {
            ToTable("Rooms");

            HasKey(x => x.RoomId);

           

            Property(x => x.IsActive)
                .IsRequired();

            Property(x => x.CreatedDate)
                .IsRequired();
        }
    }
}
