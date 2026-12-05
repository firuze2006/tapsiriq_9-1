
namespace tapsiriq_9_1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.cmbTelebe = new System.Windows.Forms.ComboBox();
            this.cmbFenn = new System.Windows.Forms.ComboBox();
            this.numQiymet = new System.Windows.Forms.NumericUpDown();
            this.btnElaveEt = new System.Windows.Forms.Button();
            this.dgvQiymetler = new System.Windows.Forms.DataGridView();
            this.lblTelebe = new System.Windows.Forms.Label();
            this.btnYenile = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.lblFenn = new System.Windows.Forms.Label();
            this.lblQiymet = new System.Windows.Forms.Label();
            this.lblOrta = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.numQiymet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQiymetler)).BeginInit();
            this.SuspendLayout();

            // cmbTelebe
            this.cmbTelebe.FormattingEnabled = true;
            this.cmbTelebe.Location = new System.Drawing.Point(275, 55);
            this.cmbTelebe.Name = "cmbTelebe";
            this.cmbTelebe.Size = new System.Drawing.Size(121, 24);
            this.cmbTelebe.TabIndex = 0;

            // cmbFenn
            this.cmbFenn.FormattingEnabled = true;
            this.cmbFenn.Location = new System.Drawing.Point(275, 105);
            this.cmbFenn.Name = "cmbFenn";
            this.cmbFenn.Size = new System.Drawing.Size(121, 24);
            this.cmbFenn.TabIndex = 1;

            // numQiymet
            this.numQiymet.Location = new System.Drawing.Point(276, 168);
            this.numQiymet.Maximum = 100;
            this.numQiymet.Minimum = 0;
            this.numQiymet.Name = "numQiymet";
            this.numQiymet.Size = new System.Drawing.Size(120, 22);
            this.numQiymet.TabIndex = 2;

            // btnElaveEt
            this.btnElaveEt.Location = new System.Drawing.Point(161, 250);
            this.btnElaveEt.Name = "btnElaveEt";
            this.btnElaveEt.Size = new System.Drawing.Size(133, 23);
            this.btnElaveEt.TabIndex = 3;
            this.btnElaveEt.Text = "Qiymet elave et";
            this.btnElaveEt.UseVisualStyleBackColor = true;

            // dgvQiymetler
            this.dgvQiymetler.ColumnHeadersHeightSizeMode =
                System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvQiymetler.Location = new System.Drawing.Point(461, 55);
            this.dgvQiymetler.Name = "dgvQiymetler";
            this.dgvQiymetler.RowHeadersWidth = 51;
            this.dgvQiymetler.RowTemplate.Height = 24;
            this.dgvQiymetler.Size = new System.Drawing.Size(476, 150);
            this.dgvQiymetler.TabIndex = 4;

            // lblTelebe
            this.lblTelebe.AutoSize = true;
            this.lblTelebe.Location = new System.Drawing.Point(158, 63);
            this.lblTelebe.Name = "lblTelebe";
            this.lblTelebe.Size = new System.Drawing.Size(89, 16);
            this.lblTelebe.TabIndex = 5;
            this.lblTelebe.Text = "Telebe secin:";

            // btnYenile
            this.btnYenile.Location = new System.Drawing.Point(321, 250);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(75, 23);
            this.btnYenile.TabIndex = 6;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.UseVisualStyleBackColor = true;

            // btnSil
            this.btnSil.Location = new System.Drawing.Point(427, 250);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(75, 23);
            this.btnSil.TabIndex = 7;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = true;

            // lblFenn
            this.lblFenn.AutoSize = true;
            this.lblFenn.Location = new System.Drawing.Point(158, 113);
            this.lblFenn.Name = "lblFenn";
            this.lblFenn.Size = new System.Drawing.Size(75, 16);
            this.lblFenn.TabIndex = 8;
            this.lblFenn.Text = "Fenn secin:";

            // lblQiymet
            this.lblQiymet.AutoSize = true;
            this.lblQiymet.Location = new System.Drawing.Point(158, 174);
            this.lblQiymet.Name = "lblQiymet";
            this.lblQiymet.Size = new System.Drawing.Size(52, 16);
            this.lblQiymet.TabIndex = 9;
            this.lblQiymet.Text = "Qiymet:";

            // lblOrta
            this.lblOrta.AutoSize = true;
            this.lblOrta.Location = new System.Drawing.Point(458, 219);
            this.lblOrta.Name = "lblOrta";
            this.lblOrta.Size = new System.Drawing.Size(171, 16);
            this.lblOrta.TabIndex = 10;
            this.lblOrta.Text = "Orta qiymet: Qiymet yoxdur";

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1015, 450);

            this.Controls.Add(this.lblOrta);
            this.Controls.Add(this.lblQiymet);
            this.Controls.Add(this.lblFenn);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnYenile);
            this.Controls.Add(this.lblTelebe);
            this.Controls.Add(this.dgvQiymetler);
            this.Controls.Add(this.btnElaveEt);
            this.Controls.Add(this.numQiymet);
            this.Controls.Add(this.cmbFenn);
            this.Controls.Add(this.cmbTelebe);

            this.Name = "Form1";
            this.Text = "Qiymet idareetme proqrami";

            ((System.ComponentModel.ISupportInitialize)(this.numQiymet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvQiymetler)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ComboBox cmbTelebe;
        private System.Windows.Forms.ComboBox cmbFenn;
        private System.Windows.Forms.NumericUpDown numQiymet;
        private System.Windows.Forms.Button btnElaveEt;
        private System.Windows.Forms.DataGridView dgvQiymetler;
        private System.Windows.Forms.Label lblTelebe;
        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Label lblFenn;
        private System.Windows.Forms.Label lblQiymet;
        private System.Windows.Forms.Label lblOrta;
    }
}
