using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace HabitTracker.Models
{
    public partial class HabitTrackerDb : DbContext
    {
        public HabitTrackerDb()
            : base("name=HabitTrackerDb1")
        {
        }

        public virtual DbSet<HabitLogs> HabitLogs { get; set; }
        public virtual DbSet<Habits> Habits { get; set; }
        public virtual DbSet<sysdiagrams> sysdiagrams { get; set; }
        public virtual DbSet<Users> Users { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Habits>()
                .HasMany(e => e.HabitLogs)
                .WithRequired(e => e.Habits)
                .HasForeignKey(e => e.habit_id)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Users>()
                .HasMany(e => e.HabitLogs)
                .WithRequired(e => e.Users)
                .HasForeignKey(e => e.user_id)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Users>()
                .HasMany(e => e.Habits)
                .WithRequired(e => e.Users)
                .HasForeignKey(e => e.user_id)
                .WillCascadeOnDelete(false);
        }
    }
}
