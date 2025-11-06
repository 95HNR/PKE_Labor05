namespace PKE_Labor05
{
    partial class FormEladasok
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.dataGridViewEladasok = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEladasok)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewEladasok
            // 
            this.dataGridViewEladasok.AllowUserToAddRows = false;
            this.dataGridViewEladasok.AllowUserToDeleteRows = false;
            this.dataGridViewEladasok.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewEladasok.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewEladasok.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridViewEladasok.Location = new System.Drawing.Point(0, 0);
            this.dataGridViewEladasok.Name = "dataGridViewEladasok";
            this.dataGridViewEladasok.ReadOnly = true;
            this.dataGridViewEladasok.RowHeadersWidth = 51;
            this.dataGridViewEladasok.RowTemplate.Height = 24;
            this.dataGridViewEladasok.Size = new System.Drawing.Size(800, 450);
            this.dataGridViewEladasok.TabIndex = 0;
            // 
            // FormEladasok
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.dataGridViewEladasok);
            this.Name = "FormEladasok";
            this.Text = "Eladási Előzmények";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewEladasok)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        // A 'FormEladasok.cs'-ben már hivatkozott vezérlő
        // private System.Windows.Forms.DataGridView dataGridViewEladasok;
        // (A 'FormEladasok.cs'-ben lévő 'private DataGridView dataGridViewEladasok;' sort
        // akár ki is törölheted, mert a Designer már deklarálja itt.)
    }
}