using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.CRUD.Estudantes;
using Microsoft.EntityFrameworkCore;

namespace API.CRUD.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Estudante> Estudantes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Estudante>()
            .Property(e => e.Id)
            .ValueGeneratedOnAdd();
            base.OnModelCreating(modelBuilder);
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=Banco.sqlite");
        }
    }
}