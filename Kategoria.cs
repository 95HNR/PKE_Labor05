using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace PKE_Labor05
{
    public class Kategoria
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Megnevezes { get; set; }

        // navigációs tulajdonság a termékekhez
        public virtual ICollection<Termek> Termekek { get; set; }

        public Kategoria()
        {
            this.Termekek = new HashSet<Termek>();
        }

        // comboBox megjelenítéshez
        public override string ToString()
        {
            return Megnevezes;
        }
    }
}