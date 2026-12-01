namespace project_akhir_stock_gudang
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            panel1 = new Panel();
            label4 = new Label();
            label1 = new Label();
            label8 = new Label();
            label6 = new Label();
            lihat_password = new CheckBox();
            tombol_batal = new Button();
            tombol_login = new Button();
            textpassword = new TextBox();
            textusername = new TextBox();
            label3 = new Label();
            label2 = new Label();
            panel2 = new Panel();
            pictureBox1 = new PictureBox();
            menuStrip1 = new MenuStrip();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(lihat_password);
            panel1.Controls.Add(tombol_batal);
            panel1.Controls.Add(tombol_login);
            panel1.Controls.Add(textpassword);
            panel1.Controls.Add(textusername);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(menuStrip1);
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(2);
            panel1.Name = "panel1";
            panel1.Size = new Size(720, 520);
            panel1.TabIndex = 0;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.Transparent;
            label4.Font = new Font("Yu Gothic", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.DarkCyan;
            label4.Location = new Point(365, 108);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(145, 32);
            label4.TabIndex = 13;
            label4.Text = " ONE-mart";
            label4.Click += label4_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Yu Gothic", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(365, 68);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(236, 32);
            label1.TabIndex = 12;
            label1.Text = "Selamat datang di";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = Color.Transparent;
            label8.Cursor = Cursors.Hand;
            label8.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Teal;
            label8.Location = new Point(612, 414);
            label8.Margin = new Padding(2, 0, 2, 0);
            label8.Name = "label8";
            label8.Size = new Size(60, 23);
            label8.TabIndex = 11;
            label8.Text = "daftar";
            label8.Visible = false;
            label8.Click += label8_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = Color.Transparent;
            label6.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(435, 414);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(176, 23);
            label6.TabIndex = 9;
            label6.Text = "belum memiliki akun?";
            label6.Visible = false;
            // 
            // lihat_password
            // 
            lihat_password.AutoSize = true;
            lihat_password.BackColor = Color.Transparent;
            lihat_password.FlatStyle = FlatStyle.Flat;
            lihat_password.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lihat_password.Location = new Point(536, 276);
            lihat_password.Margin = new Padding(2);
            lihat_password.Name = "lihat_password";
            lihat_password.Size = new Size(137, 27);
            lihat_password.TabIndex = 8;
            lihat_password.Text = "lihat password";
            lihat_password.UseVisualStyleBackColor = false;
            lihat_password.CheckedChanged += lihat_password_CheckedChanged;
            // 
            // tombol_batal
            // 
            tombol_batal.BackColor = Color.FromArgb(224, 242, 233);
            tombol_batal.FlatAppearance.BorderColor = Color.Teal;
            tombol_batal.FlatStyle = FlatStyle.Flat;
            tombol_batal.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tombol_batal.ForeColor = Color.Teal;
            tombol_batal.Location = new Point(365, 342);
            tombol_batal.Margin = new Padding(2);
            tombol_batal.Name = "tombol_batal";
            tombol_batal.Size = new Size(155, 48);
            tombol_batal.TabIndex = 7;
            tombol_batal.Text = "keluar";
            tombol_batal.UseVisualStyleBackColor = false;
            tombol_batal.Click += tombol_batal_Click;
            // 
            // tombol_login
            // 
            tombol_login.BackColor = Color.Teal;
            tombol_login.FlatAppearance.BorderSize = 0;
            tombol_login.FlatStyle = FlatStyle.Flat;
            tombol_login.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tombol_login.ForeColor = Color.White;
            tombol_login.Location = new Point(536, 342);
            tombol_login.Margin = new Padding(2);
            tombol_login.Name = "tombol_login";
            tombol_login.Size = new Size(155, 48);
            tombol_login.TabIndex = 6;
            tombol_login.Text = "login";
            tombol_login.UseVisualStyleBackColor = false;
            tombol_login.Click += tombol_login_Click;
            // 
            // textpassword
            // 
            textpassword.BackColor = Color.FromArgb(250, 253, 251);
            textpassword.BorderStyle = BorderStyle.FixedSingle;
            textpassword.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textpassword.Location = new Point(365, 230);
            textpassword.Margin = new Padding(2);
            textpassword.Name = "textpassword";
            textpassword.PlaceholderText = "masukkan password";
            textpassword.Size = new Size(326, 32);
            textpassword.TabIndex = 5;
            textpassword.UseSystemPasswordChar = true;
            textpassword.TextChanged += textBox2_TextChanged;
            // 
            // textusername
            // 
            textusername.BackColor = Color.FromArgb(250, 253, 251);
            textusername.BorderStyle = BorderStyle.FixedSingle;
            textusername.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textusername.Location = new Point(365, 173);
            textusername.Margin = new Padding(2);
            textusername.Name = "textusername";
            textusername.PlaceholderText = "masukkan username";
            textusername.Size = new Size(326, 32);
            textusername.TabIndex = 4;
            textusername.TextChanged += textnama_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(365, 207);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(82, 23);
            label3.TabIndex = 3;
            label3.Text = "password";
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(365, 144);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(85, 23);
            label2.TabIndex = 2;
            label2.Text = "username";
            label2.Click += label2_Click;
            // 
            // panel2
            // 
            panel2.BackColor = Color.IndianRed;
            panel2.Controls.Add(pictureBox1);
            panel2.Location = new Point(0, 0);
            panel2.Margin = new Padding(2);
            panel2.Name = "panel2";
            panel2.Size = new Size(300, 520);
            panel2.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Margin = new Padding(0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(300, 520);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(720, 28);
            menuStrip1.TabIndex = 14;
            menuStrip1.Text = "menuStrip1";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(720, 520);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            MainMenuStrip = menuStrip1;
            Margin = new Padding(2);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login ONE-mart";
            FormClosed += Form1_FormClosed;
            FormClosing += Form1_FormClosing;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label label2;
        private TextBox textpassword;
        private TextBox textusername;
        private Label label3;
        private Button tombol_batal;
        private Button tombol_login;
        private CheckBox lihat_password;
        private PictureBox pictureBox1;
        private Label label8;
        private Label label6;
        private Label label1;
        private Label label4;
        private MenuStrip menuStrip1;
    }
}
