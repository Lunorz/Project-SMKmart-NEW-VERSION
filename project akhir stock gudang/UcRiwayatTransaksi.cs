
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace project_akhir_stock_gudang
{
    public partial class UcRiwayatTransaksi : UserControl
    {
        static readonly Color Bingkai = Color.FromArgb(213, 235, 223);
        static readonly Color HijauTua = Color.FromArgb(31, 107, 66);
        static readonly Color Hijau = Color.FromArgb(42, 127, 80);
        static readonly Color Abu = Color.FromArgb(79, 106, 92);
        static readonly Color Merah = Color.FromArgb(169, 50, 38);

        static readonly CultureInfo Id = new CultureInfo("id-ID");

        private List<TransaksiRiwayat> _semua =
            new List<TransaksiRiwayat>();

        private Label[] _nilai = new Label[0];

        public event Action<TransaksiSimpan>? LihatStruk;
        public event Action<TransaksiSimpan>? CetakUlang;

        public UcRiwayatTransaksi()
        {
            InitializeComponent();

            _nilai = new[] {
        lblNilaiTotal,
        lblNilaiBayar,
        lblNilaiKembali
    };

            dtpDari.ValueChanged -= Berubah;
            dtpDari.ValueChanged += Berubah;

            dtpSampai.ValueChanged -= Berubah;
            dtpSampai.ValueChanged += Berubah;

            cmbStatus.SelectedIndexChanged -= Berubah;
            cmbStatus.SelectedIndexChanged += Berubah;

            txtCari.TextChanged -= Berubah;
            txtCari.TextChanged += Berubah;

            dgv.SelectionChanged -= dgv_SelectionChanged;
            dgv.SelectionChanged += dgv_SelectionChanged;

            dgv.CellFormatting -= dgv_CellFormatting;
            dgv.CellFormatting += dgv_CellFormatting;

            btnLihat.Click -= btnLihat_Click;
            btnLihat.Click += btnLihat_Click;

            btnCetak.Click -= btnCetak_Click;
            btnCetak.Click += btnCetak_Click;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
                return;

            dtpDari.Value = DateTime.Today.AddDays(-7);
            dtpSampai.Value = DateTime.Today;

            if (cmbStatus.Items.Count > 0)
                cmbStatus.SelectedIndex = 0;

            MuatDariJson();
        }



        public void MuatDariJson()
        {
            try
            {
                List<TransaksiSimpan> dataTransaksi =
                    TransaksiJsonStore.Load() ?? new List<TransaksiSimpan>();

                var hasil = dataTransaksi
                    .OrderByDescending(t => t.Tanggal)
                    .Select(t => new TransaksiRiwayat
                    {
                        No = t.NomorTransaksi,
                        Waktu = t.Tanggal,
                        Status = "Selesai",
                        Bayar = t.UangDiterima,

                        Items = (t.Barang ?? new List<DetailTransaksiSimpan>())
                            .Select(b => new BarisTransaksi
                            {
                                Nama = b.Nama,
                                Qty = b.Jumlah,
                                Harga = b.Harga
                            })
                            .ToList(),

                        DataAsli = t
                    })
                    .ToList();

                Muat(hasil);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gagal memuat riwayat transaksi:\n" + ex.Message,
                    "Kesalahan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        public void Muat(IEnumerable<TransaksiRiwayat> data)
        {
            _semua = data?.ToList()
                ?? new List<TransaksiRiwayat>();

            Terapkan();
        }

        private void Berubah(object? sender, EventArgs e)
        {
            Terapkan();
        }

        private void Terapkan()
        {
            if (dtpSampai.Value.Date < dtpDari.Value.Date)
            {
                pnlKosong.Visible = true;
                dgv.Rows.Clear();
                lblRingkasan.Text = "Rentang tanggal tidak valid";
                TampilkanDetail();
                return;
            }

            DateTime dari = dtpDari.Value.Date;
            DateTime sampai = dtpSampai.Value.Date.AddDays(1);

            string status =
                cmbStatus.SelectedIndex <= 0 ? "" : cmbStatus.Text;

            string cari = txtCari.Text.Trim();

            var hasil = _semua
                .Where(t =>
                    t.Waktu >= dari &&
                    t.Waktu < sampai &&
                    (status == "" || t.Status == status) &&
                    (
                        cari == "" ||
                        (t.No ?? "").Contains(
                            cari,
                            StringComparison.OrdinalIgnoreCase
                        )
                    )
                )
                .OrderByDescending(t => t.Waktu)
                .ToList();

            dgv.Rows.Clear();

            foreach (TransaksiRiwayat t in hasil)
            {
                int i = dgv.Rows.Add(
                    t.No,
                    t.Waktu.ToString("dd MMM yyyy HH:mm", Id),
                    t.Jumlah + " item",
                    Rp(t.Total),
                    "■ " + t.Status
                );

                dgv.Rows[i].Tag = t;
            }

            pnlKosong.Visible = hasil.Count == 0;

            decimal totalSelesai = hasil
                .Where(t => t.Status == "Selesai")
                .Sum(t => t.Total);

            lblRingkasan.Text =
                hasil.Count + " transaksi · Total " + Rp(totalSelesai);

            TampilkanDetail();
        }

        private void dgv_SelectionChanged(object? sender, EventArgs e)
        {
            TampilkanDetail();
        }

        private void dgv_CellFormatting(
            object? sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgv.Columns[e.ColumnIndex].Name != "colStatus")
                return;

            if (!(e.Value is string v))
                return;

            e.CellStyle.ForeColor =
                v.Contains("Dibatalkan") ? Merah : HijauTua;

            e.CellStyle.Font =
                new Font("Leelawadee UI", 10.5F, FontStyle.Bold);
        }

        private TransaksiRiwayat? TransaksiTerpilih()
        {
            if (dgv.CurrentRow == null)
                return null;

            return dgv.CurrentRow.Tag as TransaksiRiwayat;
        }

        private void TampilkanDetail()
        {
            dgvDetail.Rows.Clear();

            TransaksiRiwayat? t = TransaksiTerpilih();

            btnLihat.Enabled = t != null;
            btnCetak.Enabled = t != null;

            if (t == null)
            {
                lblDetailInfo.Text = "Pilih transaksi di tabel";

                foreach (Label l in _nilai)
                    l.Text = "-";

                return;
            }

            lblDetailInfo.Text =
                t.No + " · " +
                t.Waktu.ToString("dd MMM yyyy HH:mm", Id);

            foreach (var item in t.Items)
            {
                dgvDetail.Rows.Add(
                    item.Nama,
                    item.Qty,
                    Rp(item.Qty * item.Harga)
                );
            }

            _nilai[0].Text = Rp(t.Total);
            _nilai[1].Text = Rp(t.Bayar);
            _nilai[2].Text = Rp(Math.Max(0, t.Bayar - t.Total));
        }


        private void btnLihat_Click(object? sender, EventArgs e)
        {
            TransaksiRiwayat? t = TransaksiTerpilih();

            if (t == null)
                return;

            if (LihatStruk == null)
            {
                MessageBox.Show(
                    "Aksi lihat struk belum dihubungkan ke form utama.",
                    "Informasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            LihatStruk.Invoke(t.DataAsli);
        }

        private void btnCetak_Click(object? sender, EventArgs e)
        {
            TransaksiRiwayat? t = TransaksiTerpilih();

            if (t == null)
                return;

            if (CetakUlang == null)
            {
                MessageBox.Show(
                    "Aksi cetak ulang belum dihubungkan ke form utama.",
                    "Informasi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                return;
            }

            CetakUlang.Invoke(t.DataAsli);
        }

        private void Kotak_Paint(object? sender, PaintEventArgs e)
        {
            Control? c = sender as Control;

            if (c == null)
                return;

            using (Pen pen = new Pen(Bingkai))
            {
                e.Graphics.DrawRectangle(
                    pen, 0, 0, c.Width - 1, c.Height - 1
                );
            }
        }

        private void Garis_Bawah_Paint(object? sender, PaintEventArgs e)
        {
            Control? c = sender as Control;

            if (c == null)
                return;

            using (Pen pen = new Pen(Bingkai))
            {
                e.Graphics.DrawLine(
                    pen, 0, c.Height - 1, c.Width, c.Height - 1
                );
            }
        }

        private void Garis_Atas_Paint(object? sender, PaintEventArgs e)
        {
            Control? c = sender as Control;

            if (c == null)
                return;

            using (Pen pen = new Pen(Bingkai))
            {
                e.Graphics.DrawLine(
                    pen, 0, 0, c.Width, 0
                );
            }
        }

        private void HeaderDetail_Paint(object? sender, PaintEventArgs e)
        {
            Control? c = sender as Control;

            if (c == null)
                return;

            using (LinearGradientBrush b = new LinearGradientBrush(
                c.ClientRectangle,
                Hijau,
                Color.FromArgb(152, 232, 193),
                45f))
            {
                e.Graphics.FillRectangle(b, c.ClientRectangle);
            }
        }

        private void GambarKosong(object? sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle r = pnlKosong.ClientRectangle;

            if (r.Width < 50 || r.Height < 50)
                return;

            using (LinearGradientBrush lb = new LinearGradientBrush(
                r,
                Color.FromArgb(236, 248, 241),
                Color.FromArgb(246, 251, 249),
                90f))
            {
                g.FillRectangle(lb, r);
            }

            using (Pen pen = new Pen(Color.FromArgb(16, 42, 127, 80)))
            {
                for (int x = -r.Height; x < r.Width; x += 10)
                {
                    g.DrawLine(pen, x, 0, x + r.Height, r.Height);
                }
            }

            using (SolidBrush b = new SolidBrush(Color.FromArgb(18, 42, 127, 80)))
            {
                g.FillEllipse(b, r.Right - 230, r.Bottom - 120, 260, 260);
                g.FillEllipse(b, r.Left - 80, r.Bottom - 90, 200, 200);
            }

            int cx = r.Width / 2;
            int cy = r.Height / 2 - 30;
            float s = 50f;

            PointF top = new PointF(cx, cy - s);
            PointF upR = new PointF(cx + s, cy - s / 2f);
            PointF lowR = new PointF(cx + s, cy + s / 2f);
            PointF bottom = new PointF(cx, cy + s);
            PointF lowL = new PointF(cx - s, cy + s / 2f);
            PointF upL = new PointF(cx - s, cy - s / 2f);
            PointF center = new PointF(cx, cy);

            using (SolidBrush t = new SolidBrush(Color.FromArgb(189, 230, 208)))
            {
                g.FillPolygon(t, new[] { upL, top, upR, center });
            }

            using (SolidBrush l = new SolidBrush(Color.FromArgb(143, 205, 174)))
            {
                g.FillPolygon(l, new[] { upL, center, bottom, lowL });
            }

            using (SolidBrush rt = new SolidBrush(Color.FromArgb(109, 184, 148)))
            {
                g.FillPolygon(rt, new[] { center, upR, lowR, bottom });
            }

            using (StringFormat sf = new StringFormat
            {
                Alignment = StringAlignment.Center
            })
            using (SolidBrush judulBrush = new SolidBrush(Color.FromArgb(18, 55, 42)))
            using (SolidBrush subBrush = new SolidBrush(Abu))
            using (Font fJudul = new Font("Leelawadee UI", 11.5F, FontStyle.Bold))
            using (Font fSub = new Font("Leelawadee UI", 9.75F))
            {
                g.DrawString("Belum ada data", fJudul, judulBrush, cx, cy + 80, sf);
                g.DrawString("Data akan tampil di sini", fSub, subBrush, cx, cy + 104, sf);
            }
        }


        static string Rp(decimal n)
        {
            return "Rp " + n.ToString("N0", Id);
        }




    }
}
