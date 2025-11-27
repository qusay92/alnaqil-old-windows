using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace WebAPI.Models
{
    public class AmdDBContext : DbContext
    {
        public AmdDBContext(DbContextOptions<AmdDBContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Container> Containers { get; set; }
        public DbSet<Auto> Autos { get; set; }
        public DbSet<AutoImage> AutoImages { get; set; }
        public DbSet<Lookup> Lookups { get; set; }
        public DbSet<LookupValue> LookupValues { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<PaymentDetails> PaymentDetails { get; set; }
        public DbSet<ContainerImages> ContainerImages { get; set; }
        public DbSet<Resources> Resources { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasIndex(u => u.CreationUserId)
                .IsUnique(false);

            //modelBuilder.Entity<Auto>()
            //    .HasOne(x => x.Buyer)
            //    .WithMany(e => e.Autos)
            //    .HasForeignKey(x => x.BuyerId);

            //modelBuilder.Entity<Auto>()
            //    .HasOne(f => f.CreationUser)
            //    .WithMany()
            //    .HasForeignKey(f => f.CreationUserId);

            //modelBuilder.Entity<Auto>()
            //    .HasOne(f => f.ModificationUser)
            //    .WithMany()
            //    .HasForeignKey(f => f.ModificationUserId);

            //modelBuilder.Entity<Auto>()
            //    .HasOne(f => f.Buyer)
            //    .WithMany()
            //    .HasForeignKey(f => f.BuyerId);

            //modelBuilder.Entity<Auto>()
            //    .HasKey(f => new { f.BuyerId, f.CreationUserId });

            //modelBuilder.Entity<Auto>()
            //    .HasOne(f => f.Buyer)
            //    .WithMany(mu => mu.Autos)
            //    .HasForeignKey(f => f.BuyerId);

            //modelBuilder.Entity<Auto>()
            //    .HasOne(f => f.CreationUser)
            //    .WithMany(mu => mu.Autos)
            //    .HasForeignKey(f => f.CreationUserId);

            //modelBuilder.Entity<User>()
            //    .HasMany(q => q.Autos)
            //    .WithOne()
            //    .HasForeignKey(nameof(Auto.BuyerId));

            //modelBuilder.Entity<User>()
            //    .HasMany(q => q.CreatedAutos)
            //    .WithOne()
            //    .HasForeignKey(nameof(Auto.CreationUserId));

            //modelBuilder.Entity<User>().HasMany(item => item.Autos)
            //               .WithOne().HasForeignKey(item => item.BuyerId);

            //modelBuilder.Entity<Auto>().HasMany(item => item.CreationUserId)
            //               .WithOne().HasForeignKey(item => item.);
        }
    }
}
