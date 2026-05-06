using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace HabitatTracker.Core
{
    public class HabitTrackerContext: DbContext
    {
        public DbSet<Person> Persons { get; set; }
        public DbSet<HabitTask> Tasks { get; set; }
        public DbSet<Tag> Tags { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("DataSource=habits.db");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Person>()
                .HasMany(p => p.Tasks)
                .WithOne(t => t.Person)
                .HasForeignKey(t => t.PersonId);

            modelBuilder.Entity<HabitTask>()
                .HasMany(t => t.Tags)
                .WithMany(t => t.Tasks);
        }
    }
}
