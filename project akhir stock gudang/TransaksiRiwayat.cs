
using System;
using System.Collections.Generic;
using System.Linq;

namespace project_akhir_stock_gudang
{
    public class BarisTransaksi
    {
        public string Nama { get; set; } = "";
        public int Qty { get; set; }
        public decimal Harga { get; set; }
    }

    public class TransaksiRiwayat
    {
        public string No { get; set; } = "";

        public DateTime Waktu { get; set; }

        public string Status { get; set; } = "Selesai";

        public string UsernameKasir { get; set; } = "";

        public string MetodePembayaran { get; set; } = "";

        public decimal Bayar { get; set; }

        public decimal Kembalian { get; set; }

        public List<BarisTransaksi> Items { get; set; } = new();

     
        public TransaksiSimpan DataAsli { get; set; } = new();

        public int Jumlah => Items.Sum(i => i.Qty);

        public decimal Total => Items.Sum(i => (decimal)i.Qty * i.Harga);
    }
}
