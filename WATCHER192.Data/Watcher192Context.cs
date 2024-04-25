using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using WATCHER192.Data.Model;

namespace WATCHER192.Data
{
    public class Watcher192Context : DbContext
    {
        public Watcher192Context(DbContextOptions options) : base(options) { }

        DbSet<User> Users { get; set; }
        DbSet<Client> Clients { get; set; }
        DbSet<Device> Devices { get; set; }
        DbSet<Log> Logs { get; set; }
        DbSet<Notification> Notifications { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(e => e.CreationDate).HasDefaultValueSql("NOW()");
            });

            modelBuilder.Entity<Client>(entity =>
            {
                entity.Property(e => e.CreationDate).HasDefaultValueSql("NOW()");
            });

            modelBuilder.Entity<Device>(entity =>
            {
                entity.Property(e => e.CreationDate).HasDefaultValueSql("NOW()");
            });

            modelBuilder.Entity<Log>(entity =>
            {
                entity.Property(e => e.CreationDate).HasDefaultValueSql("NOW()");
            });

            modelBuilder.Entity<Notification>(entity =>
            {
                entity.Property(e => e.CreationDate).HasDefaultValueSql("NOW()");
            });
        }

    }
}
