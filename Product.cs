using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PKE_Labor05
{
    public class Termek
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(30)]
        public string Nev { get; set; }

        [StringLength(500)]
        public string Leiras { get; set; }

        [Required]
        public DateTime BevetelDatum { get; set; }

        [Required]
        public DateTime LejaratDatum { get; set; }

        [Required]
        public int Mennyiseg { get; set; }

        // uj tulajdonság a kategória azonosítójához

        [Required]
        public int KategoriaId { get; set; }

        // navigációs tulajdonság a kategóriához
        [ForeignKey("KategoriaId")]
        public virtual Kategoria Kategoria { get; set; }

        // navigációs tulajdonság az eladási élményekhez
        public virtual ICollection<EladasiElomeny> EladasiElomenyek { get; set; }

        public Termek()
        {
            this.EladasiElomenyek = new HashSet<EladasiElomeny>();
        }
    }
}