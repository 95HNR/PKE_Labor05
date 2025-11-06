using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;

namespace PKE_Labor05
{
    public partial class FormHozzaad : Form
    {
        private BoltContext context;
        private int? modositandoTermekId;

        // konstruktor módosítása
        public FormHozzaad(BoltContext kontext, int? termekId = null)
        {
            InitializeComponent();
            context = kontext;
            modositandoTermekId = termekId;

            // eseménykezelő hozzáadása
            this.Load += new System.EventHandler(this.FormHozzaad_Load);
        }

        // async változtatás
        private async void FormHozzaad_Load(object sender, EventArgs e)
        {
            cmbKategoriak.DataSource = await context.Kategoriak.ToListAsync();
            cmbKategoriak.DisplayMember = "Megnevezes";
            cmbKategoriak.ValueMember = "Id";

            if (modositandoTermekId != null)
            {
                // mennyiség növelése meglévő terméknél mód
                var termek = await context.Termekek.Include(t => t.Kategoria).FirstOrDefaultAsync(t => t.Id == modositandoTermekId);
                if (termek != null)
                {
                    cmbTipus.SelectedItem = "Meglévő termék mennyiség";
                    txtNev.Text = termek.Nev;
                    txtLeiras.Text = termek.Leiras;
                    txtMennyiseg.Text = "0";
                    dtBevetelDatum.Value = termek.BevetelDatum;
                    dtLejaratDatum.Value = termek.LejaratDatum;

                    // kategória beállítása
                    cmbKategoriak.SelectedValue = termek.KategoriaId;

                    // nem szerkeszthető mezők
                    cmbTipus.Enabled = false;
                    txtNev.Enabled = false;
                    txtLeiras.Enabled = false;
                    dtBevetelDatum.Enabled = false;
                    dtLejaratDatum.Enabled = false;
                    cmbKategoriak.Enabled = false;
                }
            }
            else
            {
                // uj termék hozzáadás mód
                cmbTipus.SelectedItem = "Új termék";
                cmbTipus.Enabled = false;

                txtNev.Clear();
                txtLeiras.Clear();
                txtMennyiseg.Text = "0";
                dtBevetelDatum.Value = DateTime.Now;
                dtLejaratDatum.Value = DateTime.Now.AddDays(7);
                if (cmbKategoriak.Items.Count > 0)
                {
                    cmbKategoriak.SelectedIndex = 0;
                }

                txtNev.Enabled = true;
                txtLeiras.Enabled = true;
                dtBevetelDatum.Enabled = true;
                dtLejaratDatum.Enabled = true;
                cmbKategoriak.Enabled = true;
            }
        }

        // async változtatás
        private async void btnHozzaad_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtMennyiseg.Text, out int mennyiseg) || mennyiseg < 0)
            {
                MessageBox.Show("A mennyiség csak pozitív szám lehet!");
                return;
            }

            try
            {
                if (modositandoTermekId == null)
                {
                    // uj termék hozzáadása
                    string nev = txtNev.Text.Trim();
                    if (string.IsNullOrWhiteSpace(nev))
                    {
                        MessageBox.Show("A termék neve kötelező!");
                        return;
                    }

                    // letező termék ellenőrzése
                    bool letezik = await context.Termekek.AnyAsync(t => t.Nev.ToLower() == nev.ToLower());
                    if (letezik)
                    {
                        MessageBox.Show("Már létezik ilyen nevű termék!");
                        return;
                    }

                    // kategória kiválasztás ellenőrzése
                    if (cmbKategoriak.SelectedValue == null)
                    {
                        MessageBox.Show("Válasszon kategóriát! (Ha a lista üres, indítsa újra az adatbázist.)");
                        return;
                    }
                    int kategoriaId = (int)cmbKategoriak.SelectedValue;

                    var ujTermek = new Termek
                    {
                        Nev = nev,
                        Leiras = txtLeiras.Text.Trim(),
                        Mennyiseg = mennyiseg,
                        BevetelDatum = dtBevetelDatum.Value,
                        LejaratDatum = dtLejaratDatum.Value,
                        KategoriaId = kategoriaId 
                    };

                    context.Termekek.Add(ujTermek);
                    MessageBox.Show("Új termék hozzáadva!");
                }
                else
                {
                    // mennyiség növelése meglévő terméknél
                    var termek = await context.Termekek.FindAsync(modositandoTermekId);
                    if (termek != null)
                    {
                        termek.Mennyiseg += mennyiseg;
                        MessageBox.Show("Mennyiség növelve!");
                    }
                }

                await context.SaveChangesAsync();
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Hiba történt a mentés során: {ex.Message}");
            }
        }
    }
}