using System;
using System.Collections.Generic;
using System.Linq;

namespace project_akhir_stock_gudang
{
    public enum StatusKedaluwarsa
    {
        Mendekati,
        Kedaluwarsa
    }

    public sealed class PeringatanKedaluwarsa
    {
        public string KodeBarang { get; init; } = "";
        public string NamaBarang { get; init; } = "";
        public DateTime TanggalKedaluwarsa { get; init; }
        public int SisaStok { get; init; }
        public int SisaHari { get; init; }
        public StatusKedaluwarsa Status { get; init; }

        public string Keterangan => Status == StatusKedaluwarsa.Kedaluwarsa
            ? "Sudah kedaluwarsa"
            : $"Kedaluwarsa dalam {Math.Max(0, SisaHari)} hari";
    }

    public static class PeringatanKedaluwarsaService
    {
        public const int BatasPeringatanHari = 30;

        public static List<PeringatanKedaluwarsa> Ambil(
            IEnumerable<LapisanStok> lapisanStok,
            DateTime? tanggalAcuan = null)
        {
            DateTime hariIni = (tanggalAcuan ?? DateTime.Today).Date;
            DateTime batas = hariIni.AddDays(BatasPeringatanHari);

            return lapisanStok
                .Where(x => x.SisaStok > 0 && x.TanggalKedaluwarsa.HasValue)
                .Select(x => new
                {
                    Lapisan = x,
                    Tanggal = x.TanggalKedaluwarsa!.Value.Date
                })
                .Where(x => x.Tanggal <= batas)
                .OrderBy(x => x.Tanggal)
                .ThenBy(x => x.Lapisan.NamaBarang)
                .Select(x => new PeringatanKedaluwarsa
                {
                    KodeBarang = x.Lapisan.KodeBarang,
                    NamaBarang = x.Lapisan.NamaBarang,
                    TanggalKedaluwarsa = x.Tanggal,
                    SisaStok = x.Lapisan.SisaStok,
                    SisaHari = (x.Tanggal - hariIni).Days,
                    Status = x.Tanggal < hariIni
                        ? StatusKedaluwarsa.Kedaluwarsa
                        : StatusKedaluwarsa.Mendekati
                })
                .ToList();
        }
    }
}
