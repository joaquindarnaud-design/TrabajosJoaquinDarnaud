using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace Tp4EntitiFramework
{
    public partial class CiudadanoDbContext : DbContext
    {
        public CiudadanoDbContext()
        {
        }

        public CiudadanoDbContext(DbContextOptions<CiudadanoDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Ciudadano> Ciudadanos { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning Mueve tu connection string fuera del código
            => optionsBuilder.UseSqlServer(@"Server=(localdb)\MSSQLLocalDB;Database=CiudadanoDb;Trusted_Connection=True;");


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
