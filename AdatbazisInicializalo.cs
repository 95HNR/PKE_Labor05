using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PKE_Labor05
{
    public class AdatbazisInicializalo : DropCreateDatabaseIfModelChanges<BoltContext>
    {
        protected override void Seed(BoltContext context)
        {
            // 1. Kategóriák létrehozása
            var kategoriaPekaru = new Kategoria { Megnevezes = "Pékáru" };
            var kategoriaTejtermek = new Kategoria { Megnevezes = "Tejtermék" };

            context.Kategoriak.Add(kategoriaPekaru);
            context.Kategoriak.Add(kategoriaTejtermek);

            // Változások mentése, hogy legyenek ID-k
            context.SaveChanges();

            // 2. Termék létrehozása kategóriával
            context.Termekek.Add(new Termek
            {
                Nev = "Kenyér",
                Leiras = "Friss fehér kenyér 500g",
                BevetelDatum = DateTime.Now,
                LejaratDatum = DateTime.Now.AddDays(3),
                Mennyiseg = 20,
                KategoriaId = kategoriaPekaru.Id // Kategória hozzárendelése
            });

            context.Termekek.Add(new Termek
            {
                Nev = "Tej",
                Leiras = "1.5% UHT",
                BevetelDatum = DateTime.Now,
                LejaratDatum = DateTime.Now.AddMonths(1),
                Mennyiseg = 50,
                KategoriaId = kategoriaTejtermek.Id // Kategória hozzárendelése
            });

            context.SaveChanges();

            base.Seed(context); // Bár itt már nem sok értelme van
        }
    }
}