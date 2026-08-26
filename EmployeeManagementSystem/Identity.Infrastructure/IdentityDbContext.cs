using Identity.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Identity.Infrastructure
{
    public class IdentityDbContext : DbContext
    {
       
        public IdentityDbContext(DbContextOptions options) : base(options) { }

      
        public DbSet<User> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<User>(entity =>
            {
                entity.HasKey(e => e.Id); 

                entity.Property(e => e.FullName)
                      .IsRequired() 
                      .HasMaxLength(150); 

                entity.Property(e => e.Mobile)
                      .IsRequired()
                      .HasMaxLength(15);
            });

            base.OnModelCreating(modelBuilder);
        }
    }
}
