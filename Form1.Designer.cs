namespace PKE_Labor05
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dataGridViewTermekek;
        private System.Windows.Forms.TextBox txtNev;
        private System.Windows.Forms.TextBox txtLeiras;
        private System.Windows.Forms.TextBox txtMennyiseg;
        private System.Windows.Forms.DateTimePicker dtBevetel;
        private System.Windows.Forms.DateTimePicker dtLejarat;
        private System.Windows.Forms.Label lblNev;
        private System.Windows.Forms.Label lblLeiras;
        private System.Windows.Forms.Label lblMennyiseg;
        private System.Windows.Forms.Label lblBevetel;
        private System.Windows.Forms.Label lblLejarat;
        private System.Windows.Forms.Button btnHozzaad;
        private System.Windows.Forms.Button btnTorol;
        private System.Windows.Forms.Button btnFrissit;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuHozzaad;
        private System.Windows.Forms.ToolStripMenuItem menuUjTermek;
        private System.Windows.Forms.ToolStripMenuItem menuMennyisegNovel;
        private System.Windows.Forms.ToolStripMenuItem menuEladas;
        private System.Windows.Forms.ToolStripMenuItem menuKereses;
        private System.Windows.Forms.Label lblKereses;
        private System.Windows.Forms.TextBox txtKereses;

        private System.Windows.Forms.ToolStripMenuItem menuEladasok;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dataGridViewTermekek = new System.Windows.Forms.DataGridView();
            this.txtNev = new System.Windows.Forms.TextBox();
            this.txtLeiras = new System.Windows.Forms.TextBox();
            this.txtMennyiseg = new System.Windows.Forms.TextBox();
            this.dtBevetel = new System.Windows.Forms.DateTimePicker();
            this.dtLejarat = new System.Windows.Forms.DateTimePicker();
            this.lblNev = new System.Windows.Forms.Label();
            this.lblLeiras = new System.Windows.Forms.Label();
            this.lblMennyiseg = new System.Windows.Forms.Label();
            this.lblBevetel = new System.Windows.Forms.Label();
            this.lblLejarat = new System.Windows.Forms.Label();
            this.btnHozzaad = new System.Windows.Forms.Button();
            this.btnTorol = new System.Windows.Forms.Button();
            this.btnFrissit = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuHozzaad = new System.Windows.Forms.ToolStripMenuItem();
            this.menuUjTermek = new System.Windows.Forms.ToolStripMenuItem();
            this.menuMennyisegNovel = new System.Windows.Forms.ToolStripMenuItem();
            this.menuEladas = new System.Windows.Forms.ToolStripMenuItem();
            this.menuEladasok = new System.Windows.Forms.ToolStripMenuItem(); // <-- INICIALIZÁLÁS
            this.menuKereses = new System.Windows.Forms.ToolStripMenuItem();
            this.lblKereses = new System.Windows.Forms.Label();
            this.txtKereses = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTermekek)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dataGridViewTermekek
            // 
            this.dataGridViewTermekek.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewTermekek.Location = new System.Drawing.Point(12, 260);
            this.dataGridViewTermekek.Name = "dataGridViewTermekek";
            this.dataGridViewTermekek.RowHeadersWidth = 51;
            this.dataGridViewTermekek.Size = new System.Drawing.Size(959, 308);
            this.dataGridViewTermekek.TabIndex = 0;
            // 
            // txtNev
            // 
            this.txtNev.Location = new System.Drawing.Point(120, 40);
            this.txtNev.Name = "txtNev";
            this.txtNev.Size = new System.Drawing.Size(200, 22);
            this.txtNev.TabIndex = 1;
            // 
            // txtLeiras
            // 
            this.txtLeiras.Location = new System.Drawing.Point(120, 70);
            this.txtLeiras.Multiline = true;
            this.txtLeiras.Name = "txtLeiras";
            this.txtLeiras.Size = new System.Drawing.Size(200, 50);
            this.txtLeiras.TabIndex = 2;
            // 
            // txtMennyiseg
            // 
            this.txtMennyiseg.Location = new System.Drawing.Point(120, 130);
            this.txtMennyiseg.Name = "txtMennyiseg";
            this.txtMennyiseg.Size = new System.Drawing.Size(200, 22);
            this.txtMennyiseg.TabIndex = 3;
            // 
            // dtBevetel
            // 
            this.dtBevetel.Location = new System.Drawing.Point(120, 160);
            this.dtBevetel.Name = "dtBevetel";
            this.dtBevetel.Size = new System.Drawing.Size(200, 22);
            this.dtBevetel.TabIndex = 4;
            // 
            // dtLejarat
            // 
            this.dtLejarat.Location = new System.Drawing.Point(120, 190);
            this.dtLejarat.Name = "dtLejarat";
            this.dtLejarat.Size = new System.Drawing.Size(200, 22);
            this.dtLejarat.TabIndex = 5;
            // 
            // lblNev
            // 
            this.lblNev.AutoSize = true;
            this.lblNev.Location = new System.Drawing.Point(20, 43);
            this.lblNev.Name = "lblNev";
            this.lblNev.Size = new System.Drawing.Size(35, 16);
            this.lblNev.TabIndex = 6;
            this.lblNev.Text = "Név:";
            // 
            // lblLeiras
            // 
            this.lblLeiras.AutoSize = true;
            this.lblLeiras.Location = new System.Drawing.Point(20, 73);
            this.lblLeiras.Name = "lblLeiras";
            this.lblLeiras.Size = new System.Drawing.Size(47, 16);
            this.lblLeiras.TabIndex = 7;
            this.lblLeiras.Text = "Leírás:";
            // 
            // lblMennyiseg
            // 
            this.lblMennyiseg.AutoSize = true;
            this.lblMennyiseg.Location = new System.Drawing.Point(20, 133);
            this.lblMennyiseg.Name = "lblMennyiseg";
            this.lblMennyiseg.Size = new System.Drawing.Size(76, 16);
            this.lblMennyiseg.TabIndex = 8;
            this.lblMennyiseg.Text = "Mennyiség:";
            // 
            // lblBevetel
            // 
            this.lblBevetel.AutoSize = true;
            this.lblBevetel.Location = new System.Drawing.Point(20, 165);
            this.lblBevetel.Name = "lblBevetel";
            this.lblBevetel.Size = new System.Drawing.Size(96, 16);
            this.lblBevetel.TabIndex = 9;
            this.lblBevetel.Text = "Bevétel dátum:";
            // 
            // lblLejarat
            // 
            this.lblLejarat.AutoSize = true;
            this.lblLejarat.Location = new System.Drawing.Point(20, 195);
            this.lblLejarat.Name = "lblLejarat";
            this.lblLejarat.Size = new System.Drawing.Size(91, 16);
            this.lblLejarat.TabIndex = 10;
            this.lblLejarat.Text = "Lejárat dátum:";
            // 
            // btnHozzaad
            // 
            this.btnHozzaad.Location = new System.Drawing.Point(350, 40);
            this.btnHozzaad.Name = "btnHozzaad";
            this.btnHozzaad.Size = new System.Drawing.Size(100, 40);
            this.btnHozzaad.TabIndex = 11;
            this.btnHozzaad.Text = "Hozzáadás";
            this.btnHozzaad.UseVisualStyleBackColor = true;
            this.btnHozzaad.Click += new System.EventHandler(this.btnHozzaad_Click);
            // 
            // btnTorol
            // 
            this.btnTorol.Location = new System.Drawing.Point(350, 90);
            this.btnTorol.Name = "btnTorol";
            this.btnTorol.Size = new System.Drawing.Size(100, 40);
            this.btnTorol.TabIndex = 12;
            this.btnTorol.Text = "Törlés";
            this.btnTorol.UseVisualStyleBackColor = true;
            this.btnTorol.Click += new System.EventHandler(this.btnTorol_Click);
            // 
            // btnFrissit
            // 
            this.btnFrissit.Location = new System.Drawing.Point(350, 140);
            this.btnFrissit.Name = "btnFrissit";
            this.btnFrissit.Size = new System.Drawing.Size(100, 40);
            this.btnFrissit.TabIndex = 13;
            this.btnFrissit.Text = "Frissítés";
            this.btnFrissit.UseVisualStyleBackColor = true;
            this.btnFrissit.Click += new System.EventHandler(this.btnFrissit_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuHozzaad,
                this.menuEladas,
                this.menuEladasok, // <-- HOZZÁADVA
                this.menuKereses});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(983, 28);
            this.menuStrip1.TabIndex = 14;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuHozzaad
            // 
            this.menuHozzaad.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.menuUjTermek,
                this.menuMennyisegNovel});
            this.menuHozzaad.Name = "menuHozzaad";
            this.menuHozzaad.Size = new System.Drawing.Size(96, 24);
            this.menuHozzaad.Text = "Hozzáadás";
            // 
            // menuUjTermek
            // 
            this.menuUjTermek.Name = "menuUjTermek";
            this.menuUjTermek.Size = new System.Drawing.Size(301, 26);
            this.menuUjTermek.Text = "Új termék hozzáadása";
            this.menuUjTermek.Click += new System.EventHandler(this.menuUjTermek_Click);
            // 
            // menuMennyisegNovel
            // 
            this.menuMennyisegNovel.Name = "menuMennyisegNovel";
            this.menuMennyisegNovel.Size = new System.Drawing.Size(301, 26);
            this.menuMennyisegNovel.Text = "Meglévő termék mennyiségének növelése";
            this.menuMennyisegNovel.Click += new System.EventHandler(this.menuMennyisegNovel_Click);
            // 
            // menuEladas
            // 
            this.menuEladas.Name = "menuEladas";
            this.menuEladas.Size = new System.Drawing.Size(66, 24);
            this.menuEladas.Text = "Eladás";
            this.menuEladas.Click += new System.EventHandler(this.menuEladas_Click);
            // 
            // menuEladasok
            // 
            this.menuEladasok.Name = "menuEladasok";
            this.menuEladasok.Size = new System.Drawing.Size(130, 24);
            this.menuEladasok.Text = "Eladási Előzmények";
            this.menuEladasok.Click += new System.EventHandler(this.menuEladasok_Click); // <-- ESEMÉNY
            // 
            // menuKereses
            // 
            this.menuKereses.Name = "menuKereses";
            this.menuKereses.Size = new System.Drawing.Size(73, 24);
            this.menuKereses.Text = "Keresés";
            this.menuKereses.Click += new System.EventHandler(this.menuKereses_Click);
            // 
            // lblKereses
            // 
            this.lblKereses.AutoSize = true;
            this.lblKereses.Location = new System.Drawing.Point(20, 223);
            this.lblKereses.Name = "lblKereses";
            this.lblKereses.Size = new System.Drawing.Size(60, 16);
            this.lblKereses.TabIndex = 15;
            this.lblKereses.Text = "Keresés:";
            // 
            // txtKereses
            // 
            this.txtKereses.Location = new System.Drawing.Point(120, 220);
            this.txtKereses.Name = "txtKereses";
            this.txtKereses.Size = new System.Drawing.Size(200, 22);
            this.txtKereses.TabIndex = 16;
            this.txtKereses.TextChanged += new System.EventHandler(this.txtKereses_TextChanged);
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(983, 580);
            this.Controls.Add(this.txtKereses);
            this.Controls.Add(this.lblKereses);
            this.Controls.Add(this.btnFrissit);
            this.Controls.Add(this.btnTorol);
            this.Controls.Add(this.btnHozzaad);
            this.Controls.Add(this.lblLejarat);
            this.Controls.Add(this.lblBevetel);
            this.Controls.Add(this.lblMennyiseg);
            this.Controls.Add(this.lblLeiras);
            this.Controls.Add(this.lblNev);
            this.Controls.Add(this.dtLejarat);
            this.Controls.Add(this.dtBevetel);
            this.Controls.Add(this.txtMennyiseg);
            this.Controls.Add(this.txtLeiras);
            this.Controls.Add(this.txtNev);
            this.Controls.Add(this.dataGridViewTermekek);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Termékek kezelése - PKE Labor 05";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTermekek)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}