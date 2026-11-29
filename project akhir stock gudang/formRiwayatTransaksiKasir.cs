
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

         
            formStruk.TampilkanStruk(transaksi);

       
            formStruk.FormClosed += (sender, e) =>
            {
                this.Show();
                this.Activate();
            };

            
            this.Hide();

            if (cetakOtomatis)
            {
                formStruk.CetakUlangDariRiwayat(transaksi);
            }

            formStruk.Show();
        }

        private void formRiwayatTransaksiKasir_FormClosed(
            object sender,
            FormClosedEventArgs e)
        {
            dashboardKasir.Show();
            dashboardKasir.Activate();
        }
    }
}
