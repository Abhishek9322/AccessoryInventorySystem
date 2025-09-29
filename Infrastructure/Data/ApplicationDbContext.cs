using Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Data
{
    public class ApplicationDbContext : IdentityDbContext<IdentityUser, IdentityRole,string>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Accessory> Accessories { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Assignment> Assignments { get; set; }
        public DbSet<Request> Requests { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            //Configure Employee
            modelBuilder.Entity<Employee>()
                .HasIndex(e => e.Email)
                .IsUnique();

            modelBuilder.Entity<Employee>()
                .Property(e => e.Email)
                .IsRequired();
            modelBuilder.Entity<Employee>()
                .Property(x => x.Department)
                .IsRequired();

            modelBuilder.Entity<Employee>()
                .Property(o => o.UserId)
                .IsRequired();
            modelBuilder.Entity<Employee>()
                .HasOne<IdentityUser>()
                .WithOne()
                .HasForeignKey<Employee>(o => o.UserId);


            //Request configuration
            modelBuilder.Entity<Request>()
                .Property(e => e.RequestDate)
                .IsRequired();

            modelBuilder.Entity<Request>()
                .Property(r => r.Status)
                .IsRequired();

            modelBuilder.Entity<Request>()
                .HasOne(x => x.Employee)
                .WithMany()
                .HasForeignKey(c => c.EmployeeId);

            modelBuilder.Entity<Request>()
                .HasOne(i => i.Accessory)
                .WithMany()
                .HasForeignKey(c => c.AccessoryId);



                

            //Configure Assignment relationships

            modelBuilder.Entity<Assignment>()
                .HasOne(a => a.Accessory)
                .WithMany()
                .HasForeignKey(e => e.AccessoryId)
                .OnDelete(DeleteBehavior.Restrict);      //restric the deleting the employee if employee has the accessory asign 

            modelBuilder.Entity<Assignment>()
                .HasOne(o => o.Employee)
                .WithMany(e => e.Assignments)
                .HasForeignKey(w => w.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Assignment>()
                .Property(a => a.Status)
                .HasConversion<string>();

            //Configure Request relationship (assuming Request entity)


            modelBuilder.Entity<Request>()
                .HasOne(x=>x.Employee)
                .WithMany(c=>c.Requests)
                .HasForeignKey(r=>r.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Request>()
                .Property(r=>r.Status)
                .HasConversion<string>();


        }


    }
}
