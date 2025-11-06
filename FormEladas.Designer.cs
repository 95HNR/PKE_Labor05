namespace PKE_Labor05
{
    partial class FormEladas
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblTermekNev;
        private System.Windows.Forms.Label lblTermekMennyiseg;
        private System.Windows.Forms.NumericUpDown numMennyiseg;
        private System.Windows.Forms.Button btnElad;
        private System.Windows.Forms.Button btnMegsem;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTermekNev = new System.Windows.Forms.Label();
            this.lblTermekMennyiseg = new System.Windows.Forms.Label();
            this.numMennyiseg = new System.Windows.Forms.NumericUpDown();
            this.btnElad = new System.Windows.Forms.Button();
            this.btnMegsem = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numMennyiseg)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTermekNev
            // 
            this.lblTermekNev.AutoSize = true;
            this.lblTermekNev.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblTermekNev.Location = new System.Drawing.Point(20, 20);
            this.lblTermekNev.Name = "lblTermekNev";
            this.lblTermekNev.Size = new System.Drawing.Size(100, 20);
            this.lblTermekNev.TabIndex = 0;
            this.lblTermekNev.Text = "Termék neve";
            // 
            // lblTermekMennyiseg
            // 
            this.lblTermekMennyiseg.AutoSize = true;
            this.lblTermekMennyiseg.Location = new System.Drawing.Point(20, 60);
            this.lblTermekMennyiseg.Name = "lblTermekMennyiseg";
            this.lblTermekMennyiseg.Size = new System.Drawing.Size(131, 17);
            this.lblTermekMennyiseg.TabIndex = 1;
            this.lblTermekMennyiseg.Text = "Eladni kívánt mennyiség:";
            // 
            // numMennyiseg
            // 
            this.numMennyiseg.Location = new System.Drawing.Point(160, 58);
            this.numMennyiseg.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numMennyiseg.Name = "numMennyiseg";
            this.numMennyiseg.Size = new System.Drawing.Size(80, 22);
            this.numMennyiseg.TabIndex = 2;
            this.numMennyiseg.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnElad
            // 
            this.btnElad.Location = new System.Drawing.Point(20, 100);
            this.btnElad.Name = "btnElad";
            this.btnElad.Size = new System.Drawing.Size(100, 30);
            this.btnElad.TabIndex = 3;
            this.btnElad.Text = "Eladás";
            this.btnElad.UseVisualStyleBackColor = true;
            this.btnElad.Click += new System.EventHandler(this.btnElad_Click);
            // 
            // btnMegsem
            // 
            this.btnMegsem.Location = new System.Drawing.Point(140, 100);
            this.btnMegsem.Name = "btnMegsem";
            this.btnMegsem.Size = new System.Drawing.Size(100, 30);
            this.btnMegsem.TabIndex = 4;
            this.btnMegsem.Text = "Mégsem";
            this.btnMegsem.UseVisualStyleBackColor = true;
            this.btnMegsem.Click += new System.EventHandler(this.btnMegsem_Click);
            // 
            // FormEladas
            // 
            this.ClientSize = new System.Drawing.Size(280, 150);
            this.Controls.Add(this.btnMegsem);
            this.Controls.Add(this.btnElad);
            this.Controls.Add(this.numMennyiseg);
            this.Controls.Add(this.lblTermekMennyiseg);
            this.Controls.Add(this.lblTermekNev);
            this.Name = "FormEladas";
            this.Text = "Termék eladása";
            ((System.ComponentModel.ISupportInitialize)(this.numMennyiseg)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}