using Microsoft.EntityFrameworkCore;
using NextPatient.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace NextPatient.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Clinic> Clinics => Set<Clinic>();
    public DbSet<Doctor> Doctors => Set<Doctor>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<Appointment> Appointments => Set<Appointment>();
    public DbSet<QueueEntry> QueueEntries => Set<QueueEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Unique public tracking token per queue entry
        modelBuilder.Entity<QueueEntry>()
            .HasIndex(q => q.TrackingToken)
            .IsUnique();

        modelBuilder.Entity<Clinic>()
            .HasIndex(c => c.LoginEmail)
            .IsUnique();

        // Fast lookups for active doctor queues & daily clinic appointments
        modelBuilder.Entity<QueueEntry>()
            .HasIndex(q => new { q.DoctorId, q.Status, q.CheckedInAt });

        modelBuilder.Entity<Appointment>()
            .HasIndex(a => new { a.ClinicId, a.DoctorId, a.ScheduledDate });

        // Doctor -> Clinic
        modelBuilder.Entity<Doctor>()
            .HasOne(d => d.Clinic)
            .WithMany(c => c.Doctors)
            .HasForeignKey(d => d.ClinicId)
            .OnDelete(DeleteBehavior.Restrict);

        // Patient -> Clinic
        modelBuilder.Entity<Patient>()
            .HasOne(p => p.Clinic)
            .WithMany(c => c.Patients)
            .HasForeignKey(p => p.ClinicId)
            .OnDelete(DeleteBehavior.Restrict);

        // Appointment relationships
        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Clinic)
            .WithMany(c => c.Appointments)
            .HasForeignKey(a => a.ClinicId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Doctor)
            .WithMany(d => d.Appointments)
            .HasForeignKey(a => a.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Appointment>()
            .HasOne(a => a.Patient)
            .WithMany(p => p.Appointments)
            .HasForeignKey(a => a.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        // QueueEntry relationships
        modelBuilder.Entity<QueueEntry>()
            .HasOne(q => q.Clinic)
            .WithMany(c => c.QueueEntries)
            .HasForeignKey(q => q.ClinicId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<QueueEntry>()
            .HasOne(q => q.Doctor)
            .WithMany(d => d.QueueEntries)
            .HasForeignKey(q => q.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<QueueEntry>()
            .HasOne(q => q.Patient)
            .WithMany(p => p.QueueEntries)
            .HasForeignKey(q => q.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<QueueEntry>()
            .HasOne(q => q.Appointment)
            .WithOne(a => a.QueueEntry)
            .HasForeignKey<QueueEntry>(q => q.AppointmentId)
            .IsRequired(false)
            .OnDelete(DeleteBehavior.SetNull);
    }
}