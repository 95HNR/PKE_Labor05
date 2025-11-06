using System;
using System.Windows.Forms;
using System.Data.Entity;

namespace PKE_Labor05
{
    public partial class FormEladas : Form
    {
        private Termek termek;
        private BoltContext context;

        public FormEladas(Termek termek, BoltContext context)
        {
            InitializeComponent();
            this.termek = termek;
            this.context = context;
            lblTermekNev.Text = termek.Nev;
            numMennyiseg.Maximum = termek.Mennyiseg;
            numMennyiseg.Value = 1;
        }

        // async változtatás
        private async void btnElad_Click(object sender, EventArgs e)
        {
            int eladott = (int)numMennyiseg.Value;

            // termek mennyiség csökkentése
            termek.Mennyiseg -= eladott;

            // eladasi előzmény rögzítése
            var elomeny = new EladasiElomeny
            {
                TermekId = termek.Id,
                Mennyiseg = eladott,
                EladasDatuma = DateTime.Now
            };
            context.EladasiElomenyek.Add(elomeny);


            if (termek.Mennyiseg <= 0)
            {
                context.Termekek.Remove(termek);
                MessageBox.Show($"{termek.Nev} készlete elfogyott, a termék törölve lett!");
            }
            else
            {
                MessageBox.Show($"{termek.Nev} eladva! Maradék mennyiség: {termek.Mennyiseg}");
            }

            try
            {
                await context.SaveChangesAsync();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba a mentés során: {ex.Message}");
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }

        private void btnMegsem_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}