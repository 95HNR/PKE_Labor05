namespace PKE_Labor05
{
    partial class FormHozzaad
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTipus;
        private System.Windows.Forms.ComboBox cmbTipus;
        private System.Windows.Forms.Label lblNev;
        private System.Windows.Forms.TextBox txtNev;
        private System.Windows.Forms.Label lblLeiras;
        private System.Windows.Forms.TextBox txtLeiras;
        private System.Windows.Forms.Label lblMennyiseg;
        private System.Windows.Forms.TextBox txtMennyiseg;
        private System.Windows.Forms.Label lblBevetelDatum;
        private System.Windows.Forms.DateTimePicker dtBevetelDatum;
        private System.Windows.Forms.Label lblLejaratDatum;
        private System.Windows.Forms.DateTimePicker dtLejaratDatum;
        private System.Windows.Forms.Button btnHozzaad;

        // uj mezők a kategória kiválasztásához
        private System.Windows.Forms.Label lblKategoria;
        private System.Windows.Forms.ComboBox cmbKategoriak;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTipus = new System.Windows.Forms.Label();
            this.cmbTipus = new System.Windows.Forms.ComboBox();
            this.lblNev = new System.Windows.Forms.Label();
            this.txtNev = new System.Windows.Forms.TextBox();
            this.lblLeiras = new System.Windows.Forms.Label();
            this.txtLeiras = new System.Windows.Forms.TextBox();
            this.lblMennyiseg = new System.Windows.Forms.Label();
            this.txtMennyiseg = new System.Windows.Forms.TextBox();
            this.lblBevetelDatum = new System.Windows.Forms.Label();
            this.dtBevetelDatum = new System.Windows.Forms.DateTimePicker();
            this.lblLejaratDatum = new System.Windows.Forms.Label();
            this.dtLejaratDatum = new System.Windows.Forms.DateTimePicker();
            this.btnHozzaad = new System.Windows.Forms.Button();
            this.lblKategoria = new System.Windows.Forms.Label();
            this.cmbKategoriak = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // lblTipus
            // 
            this.lblTipus.AutoSize = true;
            this.lblTipus.Location = new System.Drawing.Point(20, 20);
            this.lblTipus.Name = "lblTipus";
            this.lblTipus.Size = new System.Drawing.Size(120, 16);
            this.lblTipus.TabIndex = 0;
            this.lblTipus.Text = "Hozzáadás típusa:";
            // 
            // cmbTipus
            // 
            this.cmbTipus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipus.FormattingEnabled = true;
            this.cmbTipus.Items.AddRange(new object[] {
            "Új termék",
            "Meglévő termék mennyiség"});
            this.cmbTipus.Location = new System.Drawing.Point(150, 17);
            this.cmbTipus.Name = "cmbTipus";
            this.cmbTipus.Size = new System.Drawing.Size(200, 24);
            this.cmbTipus.TabIndex = 1;
            // 
            // lblNev
            // 
            this.lblNev.AutoSize = true;
            this.lblNev.Location = new System.Drawing.Point(20, 60);
            this.lblNev.Name = "lblNev";
            this.lblNev.Size = new System.Drawing.Size(35, 16);
            this.lblNev.TabIndex = 2;
            this.lblNev.Text = "Név:";
            // 
            // txtNev
            // 
            this.txtNev.Location = new System.Drawing.Point(150, 57);
            this.txtNev.Name = "txtNev";
            this.txtNev.Size = new System.Drawing.Size(200, 22);
            this.txtNev.TabIndex = 3;
            // 
            // lblLeiras
            // 
            this.lblLeiras.AutoSize = true;
            this.lblLeiras.Location = new System.Drawing.Point(20, 100);
            this.lblLeiras.Name = "lblLeiras";
            this.lblLeiras.Size = new System.Drawing.Size(47, 16);
            this.lblLeiras.TabIndex = 4;
            this.lblLeiras.Text = "Leírás:";
            // 
            // txtLeiras
            // 
            this.txtLeiras.Location = new System.Drawing.Point(150, 97);
            this.txtLeiras.Multiline = true;
            this.txtLeiras.Name = "txtLeiras";
            this.txtLeiras.Size = new System.Drawing.Size(200, 50);
            this.txtLeiras.TabIndex = 5;
            // 
            // lblMennyiseg
            // 
            this.lblMennyiseg.AutoSize = true;
            this.lblMennyiseg.Location = new System.Drawing.Point(20, 198);
            this.lblMennyiseg.Name = "lblMennyiseg";
            this.lblMennyiseg.Size = new System.Drawing.Size(76, 16);
            this.lblMennyiseg.TabIndex = 8;
            this.lblMennyiseg.Text = "Mennyiség:";
            // 
            // txtMennyiseg
            // 
            this.txtMennyiseg.Location = new System.Drawing.Point(150, 195);
            this.txtMennyiseg.Name = "txtMennyiseg";
            this.txtMennyiseg.Size = new System.Drawing.Size(200, 22);
            this.txtMennyiseg.TabIndex = 9;
            // 
            // lblBevetelDatum
            // 
            this.lblBevetelDatum.AutoSize = true;
            this.lblBevetelDatum.Location = new System.Drawing.Point(20, 233);
            this.lblBevetelDatum.Name = "lblBevetelDatum";
            this.lblBevetelDatum.Size = new System.Drawing.Size(96, 16);
            this.lblBevetelDatum.TabIndex = 10;
            this.lblBevetelDatum.Text = "Bevétel dátum:";
            // 
            // dtBevetelDatum
            // 
            this.dtBevetelDatum.Location = new System.Drawing.Point(150, 228);
            this.dtBevetelDatum.Name = "dtBevetelDatum";
            this.dtBevetelDatum.Size = new System.Drawing.Size(200, 22);
            this.dtBevetelDatum.TabIndex = 11;
            // 
            // lblLejaratDatum
            // 
            this.lblLejaratDatum.AutoSize = true;
            this.lblLejaratDatum.Location = new System.Drawing.Point(20, 268);
            this.lblLejaratDatum.Name = "lblLejaratDatum";
            this.lblLejaratDatum.Size = new System.Drawing.Size(91, 16);
            this.lblLejaratDatum.TabIndex = 12;
            this.lblLejaratDatum.Text = "Lejárat dátum:";
            // 
            // dtLejaratDatum
            // 
            this.dtLejaratDatum.Location = new System.Drawing.Point(150, 263);
            this.dtLejaratDatum.Name = "dtLejaratDatum";
            this.dtLejaratDatum.Size = new System.Drawing.Size(200, 22);
            this.dtLejaratDatum.TabIndex = 13;
            // 
            // btnHozzaad
            // 
            this.btnHozzaad.Location = new System.Drawing.Point(150, 303);
            this.btnHozzaad.Name = "btnHozzaad";
            this.btnHozzaad.Size = new System.Drawing.Size(100, 40);
            this.btnHozzaad.TabIndex = 14;
            this.btnHozzaad.Text = "Hozzáadás";
            this.btnHozzaad.UseVisualStyleBackColor = true;
            this.btnHozzaad.Click += new System.EventHandler(this.btnHozzaad_Click);
            // 
            // lblKategoria
            // 
            this.lblKategoria.AutoSize = true;
            this.lblKategoria.Location = new System.Drawing.Point(20, 163);
            this.lblKategoria.Name = "lblKategoria";
            this.lblKategoria.Size = new System.Drawing.Size(69, 16);
            this.lblKategoria.TabIndex = 6;
            this.lblKategoria.Text = "Kategória:";
            // 
            // cmbKategoriak
            // 
            this.cmbKategoriak.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKategoriak.FormattingEnabled = true;
            this.cmbKategoriak.Location = new System.Drawing.Point(150, 160);
            this.cmbKategoriak.Name = "cmbKategoriak";
            this.cmbKategoriak.Size = new System.Drawing.Size(200, 24);
            this.cmbKategoriak.TabIndex = 7;
            // 
            // FormHozzaad
            // 
            this.ClientSize = new System.Drawing.Size(400, 368);
            this.Controls.Add(this.cmbKategoriak);
            this.Controls.Add(this.lblKategoria);
            this.Controls.Add(this.btnHozzaad);
            this.Controls.Add(this.dtLejaratDatum);
            this.Controls.Add(this.lblLejaratDatum);
            this.Controls.Add(this.dtBevetelDatum);
            this.Controls.Add(this.lblBevetelDatum);
            this.Controls.Add(this.txtMennyiseg);
            this.Controls.Add(this.lblMennyiseg);
            this.Controls.Add(this.txtLeiras);
            this.Controls.Add(this.lblLeiras);
            this.Controls.Add(this.txtNev);
            this.Controls.Add(this.lblNev);
            this.Controls.Add(this.cmbTipus);
            this.Controls.Add(this.lblTipus);
            this.Name = "FormHozzaad";
            this.Text = "Termék hozzáadása / Mennyiség növelése";
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}