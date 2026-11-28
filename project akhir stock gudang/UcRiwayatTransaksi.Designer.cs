using System.Drawing;
using System.Windows.Forms;

namespace project_akhir_stock_gudang
{
    partial class UcRiwayatTransaksi
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlPage;
        private Panel pnlKiri;
        private Panel pnlFilter;
        private TableLayoutPanel tlpFilter;
        private Label lblDari;
        private DateTimePicker dtpDari;
        private Label lblSampai;
        private DateTimePicker dtpSampai;
        private Label lblStatus;
        private ComboBox cmbStatus;
        private Label lblCari;
        private TextBox txtCari;
        private Panel pnlSpasi;
        private Panel pnlTabelLuar;
        private DataGridView dgv;
        private DataGridViewTextBoxColumn colNo;
        private DataGridViewTextBoxColumn colWaktu;
        private DataGridViewTextBoxColumn colItem;
        private DataGridViewTextBoxColumn colTotal;
        private DataGridViewTextBoxColumn colStatus;
        private Panel pnlTabTitle;
        private Panel pnlTabKiri;
        private Label lblTab;
        private Panel pnlAksen;
        private Label lblRingkasan;
        private Panel pnlKosong;
        private Panel pnlDetail;
        private Panel pnlDetailHeader;
        private Label lblDetailJudul;
        private Label lblDetailInfo;
        private Panel pnlDetailIsi;
        private Label lblItemJudul;
        private DataGridView dgvDetail;
        private DataGridViewTextBoxColumn colBarang;
        private DataGridViewTextBoxColumn colQty;
        private DataGridViewTextBoxColumn colSub;
        private Panel pnlNilai;
        private TableLayoutPanel tlpNilai;
        private Label lblKeyTotal;
        private Label lblNilaiTotal;
        private Label lblKeyBayar;
        private Label lblNilaiBayar;
        private Label lblKeyKembali;
        private Label lblNilaiKembali;
        private Panel pnlDetailBawah;
        private TableLayoutPanel tlpTombol;
        private Button btnLihat;
        private Button btnCetak;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            pnlPage = new Panel();
            pnlKiri = new Panel();
            pnlTabelLuar = new Panel();
            pnlKosong = new Panel();
            dgv = new DataGridView();
            colNo = new DataGridViewTextBoxColumn();
            colWaktu = new DataGridViewTextBoxColumn();
            colItem = new DataGridViewTextBoxColumn();
            colTotal = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            pnlTabTitle = new Panel();
            lblRingkasan = new Label();
            pnlTabKiri = new Panel();
            lblTab = new Label();
            pnlAksen = new Panel();
            pnlSpasi = new Panel();
            pnlFilter = new Panel();
            tlpFilter = new TableLayoutPanel();
            lblDari = new Label();
            lblSampai = new Label();
            lblStatus = new Label();
            lblCari = new Label();
            dtpDari = new DateTimePicker();
            dtpSampai = new DateTimePicker();
            cmbStatus = new ComboBox();
            txtCari = new TextBox();
            pnlDetail = new Panel();
            pnlDetailIsi = new Panel();
            dgvDetail = new DataGridView();
            colBarang = new DataGridViewTextBoxColumn();
            colQty = new DataGridViewTextBoxColumn();
            colSub = new DataGridViewTextBoxColumn();
            pnlNilai = new Panel();
            tlpNilai = new TableLayoutPanel();
            lblKeyTotal = new Label();
            lblNilaiTotal = new Label();
            lblKeyBayar = new Label();
            lblNilaiBayar = new Label();
            lblKeyKembali = new Label();
            lblNilaiKembali = new Label();
            lblItemJudul = new Label();
            pnlDetailBawah = new Panel();
            tlpTombol = new TableLayoutPanel();
            btnLihat = new Button();
            btnCetak = new Button();
            pnlDetailHeader = new Panel();
            lblDetailJudul = new Label();
            lblDetailInfo = new Label();
            pnlPage.SuspendLayout();
            pnlKiri.SuspendLayout();
            pnlTabelLuar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
            pnlTabTitle.SuspendLayout();
            pnlTabKiri.SuspendLayout();
            pnlFilter.SuspendLayout();
            tlpFilter.SuspendLayout();
            pnlDetail.SuspendLayout();
            pnlDetailIsi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetail).BeginInit();
            pnlNilai.SuspendLayout();
            tlpNilai.SuspendLayout();
            pnlDetailBawah.SuspendLayout();
            tlpTombol.SuspendLayout();
            pnlDetailHeader.SuspendLayout();
            SuspendLayout();
            // 
            // pnlPage
            // 
            pnlPage.BackColor = Color.FromArgb(245, 251, 248);
            pnlPage.Controls.Add(pnlKiri);
            pnlPage.Controls.Add(pnlDetail);
            pnlPage.Dock = DockStyle.Fill;
            pnlPage.Location = new Point(0, 0);
            pnlPage.Name = "pnlPage";
            pnlPage.Padding = new Padding(24);
            pnlPage.Size = new Size(1100, 700);
            pnlPage.TabIndex = 0;
            // 
            // pnlKiri
            // 
            pnlKiri.BackColor = Color.FromArgb(245, 251, 248);
            pnlKiri.Controls.Add(pnlTabelLuar);
            pnlKiri.Controls.Add(pnlSpasi);
            pnlKiri.Controls.Add(pnlFilter);
            pnlKiri.Dock = DockStyle.Fill;
            pnlKiri.Location = new Point(24, 24);
            pnlKiri.Name = "pnlKiri";
            pnlKiri.Padding = new Padding(0, 0, 16, 0);
            pnlKiri.Size = new Size(692, 652);
            pnlKiri.TabIndex = 0;
            // 
            // pnlTabelLuar
            // 
            pnlTabelLuar.BackColor = Color.White;
            pnlTabelLuar.Controls.Add(pnlKosong);
            pnlTabelLuar.Controls.Add(dgv);
            pnlTabelLuar.Controls.Add(pnlTabTitle);
            pnlTabelLuar.Dock = DockStyle.Fill;
            pnlTabelLuar.Location = new Point(0, 100);
            pnlTabelLuar.Name = "pnlTabelLuar";
            pnlTabelLuar.Padding = new Padding(1);
            pnlTabelLuar.Size = new Size(676, 552);
            pnlTabelLuar.TabIndex = 0;
            pnlTabelLuar.Paint += Kotak_Paint;
            // 
            // pnlKosong
            // 
            pnlKosong.BackColor = Color.White;
            pnlKosong.Dock = DockStyle.Fill;
            pnlKosong.Location = new Point(1, 45);
            pnlKosong.Name = "pnlKosong";
            pnlKosong.Size = new Size(674, 506);
            pnlKosong.TabIndex = 0;
            pnlKosong.Visible = false;
            pnlKosong.Paint += GambarKosong;
            // 
            // dgv
            // 
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 251, 248);
            dataGridViewCellStyle1.Font = new Font("Leelawadee UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(79, 106, 92);
            dataGridViewCellStyle1.Padding = new Padding(12, 0, 12, 0);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(245, 251, 248);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(79, 106, 92);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgv.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgv.ColumnHeadersHeight = 40;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.Columns.AddRange(new DataGridViewColumn[] { colNo, colWaktu, colItem, colTotal, colStatus });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Leelawadee UI", 10.5F);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(18, 55, 42);
            dataGridViewCellStyle4.Padding = new Padding(12, 0, 12, 0);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(230, 247, 238);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(18, 55, 42);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dgv.DefaultCellStyle = dataGridViewCellStyle4;
            dgv.Dock = DockStyle.Fill;
            dgv.EnableHeadersVisualStyles = false;
            dgv.GridColor = Color.FromArgb(230, 247, 238);
            dgv.Location = new Point(1, 45);
            dgv.MultiSelect = false;
            dgv.Name = "dgv";
            dgv.ReadOnly = true;
            dgv.RowHeadersVisible = false;
            dgv.RowHeadersWidth = 51;
            dgv.RowTemplate.Height = 52;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.Size = new Size(674, 506);
            dgv.TabIndex = 1;
            dgv.CellFormatting += dgv_CellFormatting;
            dgv.SelectionChanged += dgv_SelectionChanged;
            // 
            // colNo
            // 
            colNo.FillWeight = 22F;
            colNo.HeaderText = "No. transaksi";
            colNo.MinimumWidth = 6;
            colNo.Name = "colNo";
            colNo.ReadOnly = true;
            colNo.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colWaktu
            // 
            colWaktu.FillWeight = 26F;
            colWaktu.HeaderText = "Waktu";
            colWaktu.MinimumWidth = 6;
            colWaktu.Name = "colWaktu";
            colWaktu.ReadOnly = true;
            colWaktu.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colItem
            // 
            colItem.FillWeight = 14F;
            colItem.HeaderText = "Item";
            colItem.MinimumWidth = 6;
            colItem.Name = "colItem";
            colItem.ReadOnly = true;
            colItem.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colTotal
            // 
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleRight;
            colTotal.DefaultCellStyle = dataGridViewCellStyle2;
            colTotal.FillWeight = 20F;
            colTotal.HeaderText = "Total";
            colTotal.MinimumWidth = 6;
            colTotal.Name = "colTotal";
            colTotal.ReadOnly = true;
            colTotal.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colStatus
            // 
            dataGridViewCellStyle3.Padding = new Padding(24, 0, 0, 0);
            colStatus.DefaultCellStyle = dataGridViewCellStyle3;
            colStatus.FillWeight = 18F;
            colStatus.HeaderText = "Status";
            colStatus.MinimumWidth = 6;
            colStatus.Name = "colStatus";
            colStatus.ReadOnly = true;
            colStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // pnlTabTitle
            // 
            pnlTabTitle.BackColor = Color.White;
            pnlTabTitle.Controls.Add(lblRingkasan);
            pnlTabTitle.Controls.Add(pnlTabKiri);
            pnlTabTitle.Dock = DockStyle.Top;
            pnlTabTitle.Location = new Point(1, 1);
            pnlTabTitle.Name = "pnlTabTitle";
            pnlTabTitle.Size = new Size(674, 44);
            pnlTabTitle.TabIndex = 2;
            pnlTabTitle.Paint += Garis_Bawah_Paint;
            // 
            // lblRingkasan
            // 
            lblRingkasan.BackColor = Color.Transparent;
            lblRingkasan.Dock = DockStyle.Right;
            lblRingkasan.Font = new Font("Leelawadee UI", 9.5F);
            lblRingkasan.ForeColor = Color.FromArgb(79, 106, 92);
            lblRingkasan.Location = new Point(354, 0);
            lblRingkasan.Name = "lblRingkasan";
            lblRingkasan.Padding = new Padding(0, 0, 16, 2);
            lblRingkasan.Size = new Size(320, 44);
            lblRingkasan.TabIndex = 0;
            lblRingkasan.Text = "0 transaksi · Total Rp 0";
            lblRingkasan.TextAlign = ContentAlignment.MiddleRight;
            // 
            // pnlTabKiri
            // 
            pnlTabKiri.BackColor = Color.White;
            pnlTabKiri.Controls.Add(lblTab);
            pnlTabKiri.Controls.Add(pnlAksen);
            pnlTabKiri.Dock = DockStyle.Left;
            pnlTabKiri.Location = new Point(0, 0);
            pnlTabKiri.Name = "pnlTabKiri";
            pnlTabKiri.Padding = new Padding(16, 0, 16, 0);
            pnlTabKiri.Size = new Size(172, 44);
            pnlTabKiri.TabIndex = 1;
            // 
            // lblTab
            // 
            lblTab.BackColor = Color.Transparent;
            lblTab.Dock = DockStyle.Fill;
            lblTab.Font = new Font("Leelawadee UI", 10.5F, FontStyle.Bold);
            lblTab.ForeColor = Color.FromArgb(31, 107, 66);
            lblTab.Location = new Point(16, 0);
            lblTab.Name = "lblTab";
            lblTab.Size = new Size(140, 41);
            lblTab.TabIndex = 0;
            lblTab.Text = "Transaksi saya";
            lblTab.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlAksen
            // 
            pnlAksen.BackColor = Color.FromArgb(42, 127, 80);
            pnlAksen.Dock = DockStyle.Bottom;
            pnlAksen.Location = new Point(16, 41);
            pnlAksen.Name = "pnlAksen";
            pnlAksen.Size = new Size(140, 3);
            pnlAksen.TabIndex = 1;
            // 
            // pnlSpasi
            // 
            pnlSpasi.BackColor = Color.FromArgb(245, 251, 248);
            pnlSpasi.Dock = DockStyle.Top;
            pnlSpasi.Location = new Point(0, 84);
            pnlSpasi.Name = "pnlSpasi";
            pnlSpasi.Size = new Size(676, 16);
            pnlSpasi.TabIndex = 1;
            // 
            // pnlFilter
            // 
            pnlFilter.BackColor = Color.White;
            pnlFilter.Controls.Add(tlpFilter);
            pnlFilter.Dock = DockStyle.Top;
            pnlFilter.Location = new Point(0, 0);
            pnlFilter.Name = "pnlFilter";
            pnlFilter.Padding = new Padding(16, 8, 16, 12);
            pnlFilter.Size = new Size(676, 84);
            pnlFilter.TabIndex = 2;
            pnlFilter.Paint += Kotak_Paint;
            // 
            // tlpFilter
            // 
            tlpFilter.BackColor = Color.White;
            tlpFilter.ColumnCount = 4;
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170F));
            tlpFilter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpFilter.Controls.Add(lblDari, 0, 0);
            tlpFilter.Controls.Add(lblSampai, 1, 0);
            tlpFilter.Controls.Add(lblStatus, 2, 0);
            tlpFilter.Controls.Add(lblCari, 3, 0);
            tlpFilter.Controls.Add(dtpDari, 0, 1);
            tlpFilter.Controls.Add(dtpSampai, 1, 1);
            tlpFilter.Controls.Add(cmbStatus, 2, 1);
            tlpFilter.Controls.Add(txtCari, 3, 1);
            tlpFilter.Dock = DockStyle.Fill;
            tlpFilter.Location = new Point(16, 8);
            tlpFilter.Name = "tlpFilter";
            tlpFilter.RowCount = 2;
            tlpFilter.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpFilter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpFilter.Size = new Size(644, 64);
            tlpFilter.TabIndex = 0;
            // 
            // lblDari
            // 
            lblDari.BackColor = Color.Transparent;
            lblDari.Dock = DockStyle.Fill;
            lblDari.Font = new Font("Leelawadee UI", 9F, FontStyle.Bold);
            lblDari.ForeColor = Color.FromArgb(79, 106, 92);
            lblDari.Location = new Point(0, 0);
            lblDari.Margin = new Padding(0);
            lblDari.Name = "lblDari";
            lblDari.Size = new Size(150, 24);
            lblDari.TabIndex = 0;
            lblDari.Text = "Dari";
            lblDari.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblSampai
            // 
            lblSampai.BackColor = Color.Transparent;
            lblSampai.Dock = DockStyle.Fill;
            lblSampai.Font = new Font("Leelawadee UI", 9F, FontStyle.Bold);
            lblSampai.ForeColor = Color.FromArgb(79, 106, 92);
            lblSampai.Location = new Point(150, 0);
            lblSampai.Margin = new Padding(0);
            lblSampai.Name = "lblSampai";
            lblSampai.Size = new Size(150, 24);
            lblSampai.TabIndex = 1;
            lblSampai.Text = "Sampai";
            lblSampai.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblStatus
            // 
            lblStatus.BackColor = Color.Transparent;
            lblStatus.Dock = DockStyle.Fill;
            lblStatus.Font = new Font("Leelawadee UI", 9F, FontStyle.Bold);
            lblStatus.ForeColor = Color.FromArgb(79, 106, 92);
            lblStatus.Location = new Point(300, 0);
            lblStatus.Margin = new Padding(0);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(170, 24);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Status";
            lblStatus.TextAlign = ContentAlignment.BottomLeft;
            // 
            // lblCari
            // 
            lblCari.BackColor = Color.Transparent;
            lblCari.Dock = DockStyle.Fill;
            lblCari.Font = new Font("Leelawadee UI", 9F, FontStyle.Bold);
            lblCari.ForeColor = Color.FromArgb(79, 106, 92);
            lblCari.Location = new Point(470, 0);
            lblCari.Margin = new Padding(0);
            lblCari.Name = "lblCari";
            lblCari.Size = new Size(174, 24);
            lblCari.TabIndex = 3;
            lblCari.Text = "Cari";
            lblCari.TextAlign = ContentAlignment.BottomLeft;
            // 
            // dtpDari
            // 
            dtpDari.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpDari.CustomFormat = "dd MMM yyyy";
            dtpDari.Font = new Font("Leelawadee UI", 10.5F);
            dtpDari.Format = DateTimePickerFormat.Custom;
            dtpDari.Location = new Point(0, 30);
            dtpDari.Margin = new Padding(0, 4, 12, 0);
            dtpDari.Name = "dtpDari";
            dtpDari.Size = new Size(138, 31);
            dtpDari.TabIndex = 4;
            dtpDari.ValueChanged += Berubah;
            // 
            // dtpSampai
            // 
            dtpSampai.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            dtpSampai.CustomFormat = "dd MMM yyyy";
            dtpSampai.Font = new Font("Leelawadee UI", 10.5F);
            dtpSampai.Format = DateTimePickerFormat.Custom;
            dtpSampai.Location = new Point(150, 30);
            dtpSampai.Margin = new Padding(0, 4, 12, 0);
            dtpSampai.Name = "dtpSampai";
            dtpSampai.Size = new Size(138, 31);
            dtpSampai.TabIndex = 5;
            dtpSampai.ValueChanged += Berubah;
            // 
            // cmbStatus
            // 
            cmbStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            cmbStatus.BackColor = Color.White;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Font = new Font("Leelawadee UI", 10.5F);
            cmbStatus.ForeColor = Color.FromArgb(18, 55, 42);
            cmbStatus.Items.AddRange(new object[] { "Semua status", "Selesai", "Dibatalkan" });
            cmbStatus.Location = new Point(300, 29);
            cmbStatus.Margin = new Padding(0, 4, 12, 0);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(158, 31);
            cmbStatus.TabIndex = 6;
            cmbStatus.SelectedIndexChanged += Berubah;
            // 
            // txtCari
            // 
            txtCari.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtCari.BackColor = Color.White;
            txtCari.BorderStyle = BorderStyle.FixedSingle;
            txtCari.Font = new Font("Leelawadee UI", 10.5F);
            txtCari.ForeColor = Color.FromArgb(18, 55, 42);
            txtCari.Location = new Point(470, 30);
            txtCari.Margin = new Padding(0, 4, 0, 0);
            txtCari.Name = "txtCari";
            txtCari.PlaceholderText = "Cari No. transaksi";
            txtCari.Size = new Size(174, 31);
            txtCari.TabIndex = 7;
            txtCari.TextChanged += Berubah;
            // 
            // pnlDetail
            // 
            pnlDetail.BackColor = Color.White;
            pnlDetail.Controls.Add(pnlDetailIsi);
            pnlDetail.Controls.Add(pnlDetailBawah);
            pnlDetail.Controls.Add(pnlDetailHeader);
            pnlDetail.Dock = DockStyle.Right;
            pnlDetail.Location = new Point(716, 24);
            pnlDetail.Name = "pnlDetail";
            pnlDetail.Padding = new Padding(1);
            pnlDetail.Size = new Size(360, 652);
            pnlDetail.TabIndex = 1;
            pnlDetail.Paint += Kotak_Paint;
            // 
            // pnlDetailIsi
            // 
            pnlDetailIsi.BackColor = Color.White;
            pnlDetailIsi.Controls.Add(dgvDetail);
            pnlDetailIsi.Controls.Add(pnlNilai);
            pnlDetailIsi.Controls.Add(lblItemJudul);
            pnlDetailIsi.Dock = DockStyle.Fill;
            pnlDetailIsi.Location = new Point(1, 85);
            pnlDetailIsi.Name = "pnlDetailIsi";
            pnlDetailIsi.Size = new Size(358, 494);
            pnlDetailIsi.TabIndex = 0;
            // 
            // dgvDetail
            // 
            dgvDetail.AllowUserToAddRows = false;
            dgvDetail.AllowUserToDeleteRows = false;
            dgvDetail.AllowUserToResizeRows = false;
            dgvDetail.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetail.BackgroundColor = Color.White;
            dgvDetail.BorderStyle = BorderStyle.None;
            dgvDetail.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDetail.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(245, 251, 248);
            dataGridViewCellStyle5.Font = new Font("Leelawadee UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(79, 106, 92);
            dataGridViewCellStyle5.Padding = new Padding(12, 0, 12, 0);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(245, 251, 248);
            dataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(79, 106, 92);
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvDetail.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvDetail.ColumnHeadersHeight = 34;
            dgvDetail.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDetail.Columns.AddRange(new DataGridViewColumn[] { colBarang, colQty, colSub });
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = Color.White;
            dataGridViewCellStyle8.Font = new Font("Leelawadee UI", 10F);
            dataGridViewCellStyle8.ForeColor = Color.FromArgb(18, 55, 42);
            dataGridViewCellStyle8.Padding = new Padding(12, 0, 12, 0);
            dataGridViewCellStyle8.SelectionBackColor = Color.FromArgb(230, 247, 238);
            dataGridViewCellStyle8.SelectionForeColor = Color.FromArgb(18, 55, 42);
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            dgvDetail.DefaultCellStyle = dataGridViewCellStyle8;
            dgvDetail.Dock = DockStyle.Fill;
            dgvDetail.EnableHeadersVisualStyles = false;
            dgvDetail.GridColor = Color.FromArgb(230, 247, 238);
            dgvDetail.Location = new Point(0, 34);
            dgvDetail.MultiSelect = false;
            dgvDetail.Name = "dgvDetail";
            dgvDetail.ReadOnly = true;
            dgvDetail.RowHeadersVisible = false;
            dgvDetail.RowHeadersWidth = 51;
            dgvDetail.RowTemplate.Height = 44;
            dgvDetail.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetail.Size = new Size(358, 344);
            dgvDetail.TabIndex = 0;
            // 
            // colBarang
            // 
            colBarang.FillWeight = 50F;
            colBarang.HeaderText = "Barang";
            colBarang.MinimumWidth = 6;
            colBarang.Name = "colBarang";
            colBarang.ReadOnly = true;
            colBarang.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colQty
            // 
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colQty.DefaultCellStyle = dataGridViewCellStyle6;
            colQty.FillWeight = 14F;
            colQty.HeaderText = "Qty";
            colQty.MinimumWidth = 6;
            colQty.Name = "colQty";
            colQty.ReadOnly = true;
            colQty.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // colSub
            // 
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleRight;
            colSub.DefaultCellStyle = dataGridViewCellStyle7;
            colSub.FillWeight = 36F;
            colSub.HeaderText = "Subtotal";
            colSub.MinimumWidth = 6;
            colSub.Name = "colSub";
            colSub.ReadOnly = true;
            colSub.SortMode = DataGridViewColumnSortMode.NotSortable;
            // 
            // pnlNilai
            // 
            pnlNilai.BackColor = Color.FromArgb(245, 251, 248);
            pnlNilai.Controls.Add(tlpNilai);
            pnlNilai.Dock = DockStyle.Bottom;
            pnlNilai.Location = new Point(0, 378);
            pnlNilai.Name = "pnlNilai";
            pnlNilai.Padding = new Padding(16, 10, 16, 10);
            pnlNilai.Size = new Size(358, 116);
            pnlNilai.TabIndex = 1;
            pnlNilai.Paint += Garis_Atas_Paint;
            // 
            // tlpNilai
            // 
            tlpNilai.BackColor = Color.Transparent;
            tlpNilai.ColumnCount = 2;
            tlpNilai.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tlpNilai.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tlpNilai.Controls.Add(lblKeyTotal, 0, 0);
            tlpNilai.Controls.Add(lblNilaiTotal, 1, 0);
            tlpNilai.Controls.Add(lblKeyBayar, 0, 1);
            tlpNilai.Controls.Add(lblNilaiBayar, 1, 1);
            tlpNilai.Controls.Add(lblKeyKembali, 0, 2);
            tlpNilai.Controls.Add(lblNilaiKembali, 1, 2);
            tlpNilai.Dock = DockStyle.Fill;
            tlpNilai.Location = new Point(16, 10);
            tlpNilai.Name = "tlpNilai";
            tlpNilai.RowCount = 3;
            tlpNilai.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            tlpNilai.RowStyles.Add(new RowStyle(SizeType.Percent, 33.33F));
            tlpNilai.RowStyles.Add(new RowStyle(SizeType.Percent, 33.34F));
            tlpNilai.Size = new Size(326, 96);
            tlpNilai.TabIndex = 0;
            // 
            // lblKeyTotal
            // 
            lblKeyTotal.BackColor = Color.Transparent;
            lblKeyTotal.Dock = DockStyle.Fill;
            lblKeyTotal.Font = new Font("Leelawadee UI", 10.5F, FontStyle.Bold);
            lblKeyTotal.ForeColor = Color.FromArgb(31, 107, 66);
            lblKeyTotal.Location = new Point(0, 0);
            lblKeyTotal.Margin = new Padding(0);
            lblKeyTotal.Name = "lblKeyTotal";
            lblKeyTotal.Size = new Size(130, 31);
            lblKeyTotal.TabIndex = 0;
            lblKeyTotal.Text = "Total";
            lblKeyTotal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblNilaiTotal
            // 
            lblNilaiTotal.BackColor = Color.Transparent;
            lblNilaiTotal.Dock = DockStyle.Fill;
            lblNilaiTotal.Font = new Font("Leelawadee UI", 11.5F, FontStyle.Bold);
            lblNilaiTotal.ForeColor = Color.FromArgb(31, 107, 66);
            lblNilaiTotal.Location = new Point(130, 0);
            lblNilaiTotal.Margin = new Padding(0);
            lblNilaiTotal.Name = "lblNilaiTotal";
            lblNilaiTotal.Size = new Size(196, 31);
            lblNilaiTotal.TabIndex = 1;
            lblNilaiTotal.Text = "-";
            lblNilaiTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblKeyBayar
            // 
            lblKeyBayar.BackColor = Color.Transparent;
            lblKeyBayar.Dock = DockStyle.Fill;
            lblKeyBayar.Font = new Font("Leelawadee UI", 10.5F);
            lblKeyBayar.ForeColor = Color.FromArgb(18, 55, 42);
            lblKeyBayar.Location = new Point(0, 31);
            lblKeyBayar.Margin = new Padding(0);
            lblKeyBayar.Name = "lblKeyBayar";
            lblKeyBayar.Size = new Size(130, 31);
            lblKeyBayar.TabIndex = 2;
            lblKeyBayar.Text = "Bayar";
            lblKeyBayar.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblNilaiBayar
            // 
            lblNilaiBayar.BackColor = Color.Transparent;
            lblNilaiBayar.Dock = DockStyle.Fill;
            lblNilaiBayar.Font = new Font("Leelawadee UI", 10.5F);
            lblNilaiBayar.ForeColor = Color.FromArgb(18, 55, 42);
            lblNilaiBayar.Location = new Point(130, 31);
            lblNilaiBayar.Margin = new Padding(0);
            lblNilaiBayar.Name = "lblNilaiBayar";
            lblNilaiBayar.Size = new Size(196, 31);
            lblNilaiBayar.TabIndex = 3;
            lblNilaiBayar.Text = "-";
            lblNilaiBayar.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblKeyKembali
            // 
            lblKeyKembali.BackColor = Color.Transparent;
            lblKeyKembali.Dock = DockStyle.Fill;
            lblKeyKembali.Font = new Font("Leelawadee UI", 10.5F, FontStyle.Bold);
            lblKeyKembali.ForeColor = Color.FromArgb(18, 55, 42);
            lblKeyKembali.Location = new Point(0, 62);
            lblKeyKembali.Margin = new Padding(0);
            lblKeyKembali.Name = "lblKeyKembali";
            lblKeyKembali.Size = new Size(130, 34);
            lblKeyKembali.TabIndex = 4;
            lblKeyKembali.Text = "Kembali";
            lblKeyKembali.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblNilaiKembali
            // 
            lblNilaiKembali.BackColor = Color.Transparent;
            lblNilaiKembali.Dock = DockStyle.Fill;
            lblNilaiKembali.Font = new Font("Leelawadee UI", 10.5F, FontStyle.Bold);
            lblNilaiKembali.ForeColor = Color.FromArgb(18, 55, 42);
            lblNilaiKembali.Location = new Point(130, 62);
            lblNilaiKembali.Margin = new Padding(0);
            lblNilaiKembali.Name = "lblNilaiKembali";
            lblNilaiKembali.Size = new Size(196, 34);
            lblNilaiKembali.TabIndex = 5;
            lblNilaiKembali.Text = "-";
            lblNilaiKembali.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblItemJudul
            // 
            lblItemJudul.BackColor = Color.White;
            lblItemJudul.Dock = DockStyle.Top;
            lblItemJudul.Font = new Font("Leelawadee UI", 9.5F, FontStyle.Bold);
            lblItemJudul.ForeColor = Color.FromArgb(31, 107, 66);
            lblItemJudul.Location = new Point(0, 0);
            lblItemJudul.Name = "lblItemJudul";
            lblItemJudul.Padding = new Padding(16, 0, 0, 0);
            lblItemJudul.Size = new Size(358, 34);
            lblItemJudul.TabIndex = 2;
            lblItemJudul.Text = "Rincian barang";
            lblItemJudul.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // pnlDetailBawah
            // 
            pnlDetailBawah.BackColor = Color.White;
            pnlDetailBawah.Controls.Add(tlpTombol);
            pnlDetailBawah.Dock = DockStyle.Bottom;
            pnlDetailBawah.Location = new Point(1, 579);
            pnlDetailBawah.Name = "pnlDetailBawah";
            pnlDetailBawah.Padding = new Padding(16);
            pnlDetailBawah.Size = new Size(358, 72);
            pnlDetailBawah.TabIndex = 1;
            pnlDetailBawah.Paint += Garis_Atas_Paint;
            // 
            // tlpTombol
            // 
            tlpTombol.BackColor = Color.Transparent;
            tlpTombol.ColumnCount = 2;
            tlpTombol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpTombol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpTombol.Controls.Add(btnLihat, 0, 0);
            tlpTombol.Controls.Add(btnCetak, 1, 0);
            tlpTombol.Dock = DockStyle.Fill;
            tlpTombol.Location = new Point(16, 16);
            tlpTombol.Name = "tlpTombol";
            tlpTombol.RowCount = 1;
            tlpTombol.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTombol.Size = new Size(326, 40);
            tlpTombol.TabIndex = 0;
            // 
            // btnLihat
            // 
            btnLihat.BackColor = Color.White;
            btnLihat.Cursor = Cursors.Hand;
            btnLihat.Dock = DockStyle.Fill;
            btnLihat.FlatAppearance.BorderColor = Color.FromArgb(42, 127, 80);
            btnLihat.FlatAppearance.MouseOverBackColor = Color.FromArgb(230, 247, 238);
            btnLihat.FlatStyle = FlatStyle.Flat;
            btnLihat.Font = new Font("Leelawadee UI", 10.5F);
            btnLihat.ForeColor = Color.FromArgb(31, 107, 66);
            btnLihat.Location = new Point(0, 0);
            btnLihat.Margin = new Padding(0, 0, 6, 0);
            btnLihat.Name = "btnLihat";
            btnLihat.Size = new Size(157, 40);
            btnLihat.TabIndex = 0;
            btnLihat.Text = "Lihat struk";
            btnLihat.UseVisualStyleBackColor = false;
            btnLihat.Click += btnLihat_Click;
            // 
            // btnCetak
            // 
            btnCetak.BackColor = Color.FromArgb(42, 127, 80);
            btnCetak.Cursor = Cursors.Hand;
            btnCetak.Dock = DockStyle.Fill;
            btnCetak.FlatAppearance.BorderSize = 0;
            btnCetak.FlatAppearance.MouseOverBackColor = Color.FromArgb(31, 107, 66);
            btnCetak.FlatStyle = FlatStyle.Flat;
            btnCetak.Font = new Font("Leelawadee UI", 10.5F, FontStyle.Bold);
            btnCetak.ForeColor = Color.White;
            btnCetak.Location = new Point(169, 0);
            btnCetak.Margin = new Padding(6, 0, 0, 0);
            btnCetak.Name = "btnCetak";
            btnCetak.Size = new Size(157, 40);
            btnCetak.TabIndex = 1;
            btnCetak.Text = "Cetak ulang";
            btnCetak.UseVisualStyleBackColor = false;
            btnCetak.Click += btnCetak_Click;
            // 
            // pnlDetailHeader
            // 
            pnlDetailHeader.BackColor = Color.FromArgb(31, 107, 66);
            pnlDetailHeader.Controls.Add(lblDetailJudul);
            pnlDetailHeader.Controls.Add(lblDetailInfo);
            pnlDetailHeader.Dock = DockStyle.Top;
            pnlDetailHeader.Location = new Point(1, 1);
            pnlDetailHeader.Name = "pnlDetailHeader";
            pnlDetailHeader.Padding = new Padding(20, 12, 20, 14);
            pnlDetailHeader.Size = new Size(358, 84);
            pnlDetailHeader.TabIndex = 2;
            // 
            // lblDetailJudul
            // 
            lblDetailJudul.BackColor = Color.Transparent;
            lblDetailJudul.Dock = DockStyle.Fill;
            lblDetailJudul.Font = new Font("Leelawadee UI", 13.5F, FontStyle.Bold);
            lblDetailJudul.ForeColor = Color.White;
            lblDetailJudul.Location = new Point(20, 12);
            lblDetailJudul.Name = "lblDetailJudul";
            lblDetailJudul.Size = new Size(318, 36);
            lblDetailJudul.TabIndex = 0;
            lblDetailJudul.Text = "Detail transaksi";
            lblDetailJudul.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDetailInfo
            // 
            lblDetailInfo.BackColor = Color.Transparent;
            lblDetailInfo.Dock = DockStyle.Bottom;
            lblDetailInfo.Font = new Font("Leelawadee UI", 9.75F);
            lblDetailInfo.ForeColor = Color.FromArgb(213, 235, 223);
            lblDetailInfo.Location = new Point(20, 48);
            lblDetailInfo.Name = "lblDetailInfo";
            lblDetailInfo.Size = new Size(318, 22);
            lblDetailInfo.TabIndex = 1;
            lblDetailInfo.Text = "Pilih transaksi di tabel";
            lblDetailInfo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // UcRiwayatTransaksi
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(245, 251, 248);
            Controls.Add(pnlPage);
            Font = new Font("Leelawadee UI", 10.5F);
            Name = "UcRiwayatTransaksi";
            Size = new Size(1100, 700);
            pnlPage.ResumeLayout(false);
            pnlKiri.ResumeLayout(false);
            pnlTabelLuar.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
            pnlTabTitle.ResumeLayout(false);
            pnlTabKiri.ResumeLayout(false);
            pnlFilter.ResumeLayout(false);
            tlpFilter.ResumeLayout(false);
            tlpFilter.PerformLayout();
            pnlDetail.ResumeLayout(false);
            pnlDetailIsi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDetail).EndInit();
            pnlNilai.ResumeLayout(false);
            tlpNilai.ResumeLayout(false);
            pnlDetailBawah.ResumeLayout(false);
            tlpTombol.ResumeLayout(false);
            pnlDetailHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
    }
}