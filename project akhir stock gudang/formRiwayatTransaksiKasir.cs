
using System;
using System.Windows.Forms;

namespace project_akhir_stock_gudang
{
    public partial class formRiwayatTransaksiKasir : Form
    {
        private readonly Dashboard_kasir dashboardKasir;

        public formRiwayatTransaksiKasir(Dashboard_kasir dashboard)
        {
            InitializeComponent();

            dashboardKasir = dashboard;

            lblKembaliKeKasir.BringToFront();
            AturPosisiTombolKembali();

          
            ucRiwayatTransaksi1.LihatStruk +=
                UcRiwayatTransaksi1_LihatStruk;

            ucRiwayatTransaksi1.CetakUlang +=
                UcRiwayatTransaksi1_CetakUlang;
        }

    
        private void UcRiwayatTransaksi1_LihatStruk(
            TransaksiSimpan transaksi)
        {
            BukaStrukRiwayat(transaksi, false);
        }

  
        private void UcRiwayatTransaksi1_CetakUlang(
            TransaksiSimpan transaksi)
        {
            BukaStrukRiwayat(transaksi, true);
        }



        private void BukaStrukRiwayat(
            TransaksiSimpan transaksi,
            bool cetakOtomatis)
        {
            if (transaksi == null)
            {
                MessageBox.Show(
                    "Data transaksi tidak ditemukan.",
                    "Peringatan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            Dashboard_Struck formStruk =
                new Dashboard_Struck(
                    dashboardKasir.UsernameKasir,
                    true
                );

            if (cetakOtomatis)
            {
                
                formStruk.CetakUlangDariRiwayat(transaksi);
            }
            else
            {
              
                formStruk.TampilkanStruk(transaksi);
            }

            formStruk.Show(this);
        }


        private void formRiwayatTransaksiKasir_FormClosed(
            object sender,
            FormClosedEventArgs e)
        {
            dashboardKasir.Show();
            dashboardKasir.Activate();
        }

        private void lblKembaliKeKasir_Click(object? sender, EventArgs e)
        {
            Close();
        }

        private void formRiwayatTransaksiKasir_Resize(object? sender, EventArgs e)
        {
            AturPosisiTombolKembali();
        }

        private void AturPosisiTombolKembali()
        {
            if (ClientSize.Width <= 0)
                return;

            lblKembaliKeKasir.Location = new Point(
                Math.Max(0, ClientSize.Width - lblKembaliKeKasir.Width - 16),
                8);
            lblKembaliKeKasir.BringToFront();
        }
    }
}
