using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;
using Microsoft.VisualBasic;

namespace PKE_Labor05
{
    public partial class Form1 : Form
    {
        private BoltContext context = new BoltContext();

        public Form1()
        {
            InitializeComponent();
            dataGridViewTermekek.CellDoubleClick += dataGridViewTermekek_CellDoubleClick;
        }

        // async változtatás
        private async void Form1_Load(object sender, EventArgs e)
        {
            await TermekListaFrissit();
        }

        // async változtatás
        private async Task TermekListaFrissit()
        {
            // 
            var termekek = await context.Termekek
                                        .Include(t => t.Kategoria)
                                        .Select(t => new {
                                            t.Id,
                                            t.Nev,
                                            Kategoria = t.Kategoria.Megnevezes, 
                                            t.Leiras,
                                            t.Mennyiseg,
                                            t.BevetelDatum,
                                            t.LejaratDatum
                                        })
                                        .ToListAsync();

            dataGridViewTermekek.DataSource = termekek;
        }

        // async változtatás
        private async void btnHozzaad_Click(object sender, EventArgs e)
        {
            await HozzaadFormMegnyitas(null);
        }

        // async változtatás
        private async void btnTorol_Click(object sender, EventArgs e)
        {
            if (dataGridViewTermekek.CurrentRow == null)
            {
                MessageBox.Show("Nincs kiválasztott termék!");
                return;
            }

            int id = (int)dataGridViewTermekek.CurrentRow.Cells["Id"].Value;
            var torlendo = await context.Termekek.FindAsync(id);

            if (torlendo != null)
            {
                if (MessageBox.Show($"Biztos törölni szeretné a(z) '{torlendo.Nev}' terméket?",
                    "Megerősítés", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    context.Termekek.Remove(torlendo);
                    await context.SaveChangesAsync();
                    await TermekListaFrissit();
                }
            }
        }

        // async változtatás
        private async void btnFrissit_Click(object sender, EventArgs e)
        {
            await TermekListaFrissit();
        }

        // segedfüggvény a hozzáadás/módosítás ablak megnyitására
        private async Task HozzaadFormMegnyitas(int? termekId)
        {
            using (FormHozzaad form = new FormHozzaad(context, termekId))
            {
                var eredmeny = form.ShowDialog();
                if (eredmeny == DialogResult.OK)
                {
                    await TermekListaFrissit();
                }
            }
        }


        // ketfele módon is megnyitható a hozzáadás/módosítás ablak async változtatás
        private async void menuUjTermek_Click(object sender, EventArgs e)
        {
            await HozzaadFormMegnyitas(null);
        }

        // async változtatás
        private async void menuMennyisegNovel_Click(object sender, EventArgs e)
        {
            if (dataGridViewTermekek.CurrentRow == null)
            {
                MessageBox.Show("Válasszon ki egy terméket, amelyhez mennyiséget szeretne hozzáadni!");
                return;
            }

            int id = (int)dataGridViewTermekek.CurrentRow.Cells["Id"].Value;
            await HozzaadFormMegnyitas(id); // Átadjuk a kiválasztott termék ID-jét
        }

        // dupla kattintásra is megnyitható az eladás ablak
        private async void dataGridViewTermekek_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int id = (int)dataGridViewTermekek.Rows[e.RowIndex].Cells["Id"].Value;
                var termek = await context.Termekek.FindAsync(id);

                if (termek != null)
                {
                    await EladasFormMegnyitas(termek);
                }
            }
        }

        // async változtatás
        private async void menuEladas_Click(object sender, EventArgs e)
        {
            if (dataGridViewTermekek.CurrentRow != null)
            {
                int id = (int)dataGridViewTermekek.CurrentRow.Cells["Id"].Value;
                var termek = await context.Termekek.FindAsync(id);

                if (termek != null)
                {
                    await EladasFormMegnyitas(termek);
                }
            }
            else
            {
                MessageBox.Show("Válasszon ki egy terméket az eladáshoz!");
            }
        }

        // segedfüggvény az eladás ablak megnyitására async változtatás
        private async Task EladasFormMegnyitas(Termek termek)
        {
            using (FormEladas form = new FormEladas(termek, context))
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    await TermekListaFrissit();
                }
            }
        }


        // async kereses változtatás
        private async void menuKereses_Click(object sender, EventArgs e)
        {
            string keresNev = InputBox("Adja meg a keresett termék nevét:", "Termék keresés");
            if (!string.IsNullOrWhiteSpace(keresNev))
            {
                await KeresesVegrehajtas(keresNev, sender);
            }
        }

        // async változtatás
        private async void txtKereses_TextChanged(object sender, EventArgs e)
        {
            string keres = txtKereses.Text.Trim().ToLower();
            if (string.IsNullOrEmpty(keres))
            {
                await TermekListaFrissit();
            }
            else
            {
                await KeresesVegrehajtas(keres, sender);
            }
        }

        // async változtatás
        private async Task KeresesVegrehajtas(string keresendo, object sender)
        {
            var talalatok = await context.Termekek
                .Include(t => t.Kategoria)
                .Where(t => t.Nev.ToLower().Contains(keresendo.ToLower()) ||
                            t.Kategoria.Megnevezes.ToLower().Contains(keresendo.ToLower()))
                .Select(t => new {
                    t.Id,
                    t.Nev,
                    Kategoria = t.Kategoria.Megnevezes,
                    t.Leiras,
                    t.Mennyiseg,
                    t.BevetelDatum,
                    t.LejaratDatum
                })
                .ToListAsync();

            if (talalatok.Count == 0 && sender is ToolStripMenuItem) // Csak ha a menüből jött
                MessageBox.Show("Nincs ilyen nevű vagy kategóriájú termék az adatban.");

            dataGridViewTermekek.DataSource = talalatok;
        }


        // segedfüggvény egyszerű inputbox létrehozására
        private string InputBox(string prompt, string title)
        {
            Form promptForm = new Form()
            {
                Width = 400,
                Height = 150,
                Text = title,
                StartPosition = FormStartPosition.CenterParent
            };

            Label textLabel = new Label() { Left = 20, Top = 20, Text = prompt, AutoSize = true };
            TextBox inputBox = new TextBox() { Left = 20, Top = 50, Width = 340 };
            Button confirmation = new Button() { Text = "OK", Left = 270, Width = 90, Top = 80, DialogResult = DialogResult.OK };

            promptForm.Controls.Add(textLabel);
            promptForm.Controls.Add(inputBox);
            promptForm.Controls.Add(confirmation);
            promptForm.AcceptButton = confirmation;

            return promptForm.ShowDialog() == DialogResult.OK ? inputBox.Text : "";
        }

        // eladasok menü megnyitása
        private void menuEladasok_Click(object sender, EventArgs e)
        {
            using (FormEladasok form = new FormEladasok(context))
            {
                form.ShowDialog();
            }
        }
    }
}