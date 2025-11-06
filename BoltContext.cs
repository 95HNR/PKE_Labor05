using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PKE_Labor05
{
    public class BoltContext : DbContext
    {
        public BoltContext() : base("name=BoltAdatbazis")
        {
        }

        public DbSet<Termek> Termekek { get; set; }

        // --- ÚJ DBSET-EK A FELADATKIÍRÁS ALAPJÁN ---
        public DbSet<Kategoria> Kategoriak { get; set; }
        public DbSet<EladasiElomeny> EladasiElomenyek { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Beállítjuk a kapcsolatokat (opcionális, de szép gyakorlat)

            // Egy Kategóriának több Terméke lehet
            modelBuilder.Entity<Kategoria>()
                .HasMany(k => k.Termekek)
                .WithRequired(t => t.Kategoria)
                .HasForeignKey(t => t.KategoriaId)
                .WillCascadeOnDelete(false); // Törléskor ne vigye magával a termékeket

            // Egy Terméknek több Eladási Előzménypontja lehet
            modelBuilder.Entity<Termek>()
                .HasMany(t => t.EladasiElomenyek)
                .WithRequired(e => e.Termek)
                .HasForeignKey(e => e.TermekId)
                .WillCascadeOnDelete(true); // Ha törlődik a termék, törlődjön az előzmény is

            base.OnModelCreating(modelBuilder);
        }
    }
}