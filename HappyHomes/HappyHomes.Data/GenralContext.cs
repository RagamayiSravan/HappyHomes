
using HappyHomes.Data.Entities;
using HappyHomes.Data.Mapping;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Runtime.Remoting.Contexts;

namespace HappyHomes.Data
{
    public class GeneralContext : DbContext
    {
        public GeneralContext()
            : base("name=DBEntities") // match Web.config
        {
            Database.SetInitializer<GeneralContext>(null);
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<User> Users { get; set; }

   

        public DbSet<Room> Rooms { get; set; }



        public DbSet<Payment> Payments { get; set; }

        // =============================
        // Fluent API Mapping
        // =============================

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Configurations.Add(new UserMap());
            modelBuilder.Configurations.Add(new StudentMap());
            modelBuilder.Configurations.Add(new RoomMap());
            modelBuilder.Configurations.Add(new PaymentMap());
            base.OnModelCreating(modelBuilder);
        }
    }
}