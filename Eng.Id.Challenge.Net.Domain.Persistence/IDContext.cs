using Eng.Id.Challenge.Net.Domain.Entities;
using Eng.Id.Challenge.Net.Domain.Persistence.Configuration;
using Microsoft.EntityFrameworkCore;
using System;

namespace Eng.Id.Challenge.Net.Domain.Persistence
{
    public class IDContext : DbContext
    {
        public IDContext(DbContextOptions<IDContext> options) : base(options)
        {
        }

        public DbSet<City> Cities { get; set; }
        public DbSet<Country> Countries { get; set; }
        public DbSet<School> Schools { get; set; }
        public DbSet<Exchange> Exchanges { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder
               .ApplyConfiguration(new SchoolConfiguration());

            modelBuilder.Seed();
        }

        public override int SaveChanges()
        {
            var now = DateTime.Now;

            foreach (var changedEntity in ChangeTracker.Entries())
            {
                if (changedEntity.Entity is BaseEntity entity)
                {
                    switch (changedEntity.State)
                    {
                        case EntityState.Added:
                            entity.CreatedAt = now;
                            entity.UpdatedAt = now;
                            break;

                        case EntityState.Modified:
                            Entry(entity).Property(x => x.CreatedAt).IsModified = false;
                            entity.UpdatedAt = now;
                            break;
                    }
                }
            }

            return base.SaveChanges();
        }
    }
}