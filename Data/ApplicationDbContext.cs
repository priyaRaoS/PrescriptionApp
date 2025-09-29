using Microsoft.EntityFrameworkCore;
using PrescriptionApp.Models;
using System;

namespace PrescriptionApp.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Prescription> Prescriptions { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Prescription>().HasData(
                new Prescription { PrescriptionId = 1, MedicationName = "Atorvastatin", FillStatus = "Filled", Cost = 12.06, RequestTime = new DateTime(2025, 1, 8, 18, 0, 0) },
                new Prescription { PrescriptionId = 2, MedicationName = "Simvastatin", FillStatus = "Pending", Cost = 8.88, RequestTime = new DateTime(2025, 2, 12, 4, 20, 0) },
                new Prescription { PrescriptionId = 3, MedicationName = "Omeprazole", FillStatus = "New", Cost = 9.34, RequestTime = new DateTime(2025, 3, 11, 7, 25, 0) },
                new Prescription { PrescriptionId = 4, MedicationName = "Losartan", FillStatus = "Pending", Cost = 13.11, RequestTime = new DateTime(2025, 1, 21, 3, 10, 0) },
                new Prescription { PrescriptionId = 5, MedicationName = "Sertraline", FillStatus = "Filled", Cost = 11.11, RequestTime = new DateTime(2025, 3, 11, 4, 15, 0) }
            );
        }
    }
}