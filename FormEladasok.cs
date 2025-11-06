using System;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;

namespace PKE_Labor05
{
    public partial class FormEladasok : Form
    {
        private BoltContext context;
        private DataGridView dataGridViewEladasok;

        public FormEladasok(BoltContext kontext)
        {
            InitializeComponent(); 
            this.context = kontext;
            this.Load += new System.EventHandler(this.FormEladasok_Load);
        }

        // async változtatás
        private async void FormEladasok_Load(object sender, EventArgs e)
        {
            await AdatokBetoltese();
        }

        // async változtatás
        private async Task AdatokBetoltese()
        {
            try
            {
                // lekerdezzük az eladási előzményeket a termék és kategória adatokkal együtt
                var eladasok = await context.EladasiElomenyek
                    .Include(e => e.Termek.Kategoria)
                    .Select(e => new
                    {
                        TermekNev = e.Termek.Nev,
                        Kategoria = e.Termek.Kategoria.Megnevezes,
                        EladottMennyiseg = e.Mennyiseg,
                        Datum = e.EladasDatuma
                    })
                    .OrderByDescending(e => e.Datum)
                    .ToListAsync();

                dataGridViewEladasok.DataSource = eladasok;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba az adatok betöltésekor: {ex.Message}");
            }
        }
    }
}