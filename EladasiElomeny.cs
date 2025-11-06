using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PKE_Labor05
{
    public class EladasiElomeny
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int TermekId { get; set; }

        [Required]
        public int Mennyiseg { get; set; }

        [Required]
        public DateTime EladasDatuma { get; set; }

        // Navigációs tulajdonságok
        [ForeignKey("TermekId")]
        public virtual Termek Termek { get; set; }
    }
}