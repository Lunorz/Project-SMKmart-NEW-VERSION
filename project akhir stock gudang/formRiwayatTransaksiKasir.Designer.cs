namespace project_akhir_stock_gudang
{
    partial class formRiwayatTransaksiKasir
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
            ucRiwayatTransaksi1 = new UcRiwayatTransaksi();
            SuspendLayout();
            // 
            // ucRiwayatTransaksi1
            // 
            ucRiwayatTransaksi1.BackColor = Color.FromArgb(245, 251, 248);
            ucRiwayatTransaksi1.Dock = DockStyle.Fill;
            ucRiwayatTransaksi1.Font = new Font("Leelawadee UI", 10.5F);
            ucRiwayatTransaksi1.Location = new Point(0, 0);
            ucRiwayatTransaksi1.Name = "ucRiwayatTransaksi1";
            ucRiwayatTransaksi1.Size = new Size(1082, 653);
            ucRiwayatTransaksi1.TabIndex = 0;
            // 
            // formRiwayatTransaksiKasir
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1082, 653);
            Controls.Add(ucRiwayatTransaksi1);
            Name = "formRiwayatTransaksiKasir";
            Text = "formRiwayatTransaksiKasir";
            WindowState = FormWindowState.Maximized;
            FormClosed += formRiwayatTransaksiKasir_FormClosed;
            ResumeLayout(false);
        }

        #endregion

        private UcRiwayatTransaksi ucRiwayatTransaksi1;
    }
}