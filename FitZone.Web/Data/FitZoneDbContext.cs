using FitZone.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace FitZone.Web.Data;

public class FitZoneDbContext : DbContext
{
    public FitZoneDbContext(DbContextOptions<FitZoneDbContext> options) : base(options) { }

    public DbSet<MembershipPlan> MembershipPlans { get; set; }
    public DbSet<Member> Members { get; set; }
    public DbSet<Attendance> Attendances { get; set; }
    public DbSet<Trainer> Trainers { get; set; }
    public DbSet<TrainingClass> TrainingClasses { get; set; }
    public DbSet<ClassBooking> ClassBookings { get; set; }
    public DbSet<Equipment> Equipment { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Deleting a plan keeps its members (their plan becomes empty)
        modelBuilder.Entity<Member>()
            .HasOne(m => m.MembershipPlan)
            .WithMany(p => p.Members)
            .HasForeignKey(m => m.MembershipPlanId)
            .OnDelete(DeleteBehavior.SetNull);

        // Deleting a trainer keeps their classes (trainer becomes unassigned)
        modelBuilder.Entity<TrainingClass>()
            .HasOne(c => c.Trainer)
            .WithMany(t => t.TrainingClasses)
            .HasForeignKey(c => c.TrainerId)
            .OnDelete(DeleteBehavior.SetNull);

        // Deleting a member removes their attendance and bookings
        modelBuilder.Entity<Attendance>()
            .HasOne(a => a.Member)
            .WithMany(m => m.Attendances)
            .HasForeignKey(a => a.MemberId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ClassBooking>()
            .HasOne(b => b.Member)
            .WithMany(m => m.ClassBookings)
            .HasForeignKey(b => b.MemberId)
            .OnDelete(DeleteBehavior.Cascade);

        // Deleting a class removes its bookings
        modelBuilder.Entity<ClassBooking>()
            .HasOne(b => b.TrainingClass)
            .WithMany(c => c.ClassBookings)
            .HasForeignKey(b => b.TrainingClassId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}