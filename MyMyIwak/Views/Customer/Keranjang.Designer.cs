namespace MyMyIwak.Views.Customer
{
    partial class Keranjang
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
            Label lblJudul;
            sidebarCustomer1 = new SidebarCustomer();
            panel1 = new Panel();
            pnlJumlah1 = new Panel();
            btnTambah1 = new Button();
            lblJumlah1 = new Label();
            btnKurang1 = new Button();
            lblHarga1 = new Label();
            lblNamaIkan1 = new Label();
            btnFotoIkan1 = new Button();
            chkPilih1 = new CheckBox();
            panel2 = new Panel();
            panel3 = new Panel();
            btnTambah2 = new Button();
            lblJumlah2 = new Label();
            btnKurang2 = new Button();
            lblHarga2 = new Label();
            lblNamaIkan2 = new Label();
            btnFotoIkan2 = new Button();
            chkPilih2 = new CheckBox();
            pnlRingkasan = new Panel();
            lblLayananPengiriman = new Label();
            cmbLayananPengiriman = new ComboBox();
            lblTotalHarga = new Label();
            lblNilaiTotal = new Label();
            btnCheckout = new Button();
            lblPratinjau = new Label();
            lblJudul = new Label();
            panel1.SuspendLayout();
            pnlJumlah1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            pnlRingkasan.SuspendLayout();
            SuspendLayout();
            // 
            // sidebarCustomer1
            // 
            sidebarCustomer1.Location = new Point(0, -36);
            sidebarCustomer1.Name = "sidebarCustomer1";
            sidebarCustomer1.Size = new Size(497, 1080);
            sidebarCustomer1.TabIndex = 0;
            // 
            // panel1
            // 
            panel1.BackColor = Color.WhiteSmoke;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(pnlJumlah1);
            panel1.Controls.Add(lblHarga1);
            panel1.Controls.Add(lblNamaIkan1);
            panel1.Controls.Add(btnFotoIkan1);
            panel1.Controls.Add(chkPilih1);
            panel1.Location = new Point(569, 191);
            panel1.Name = "panel1";
            panel1.Size = new Size(1299, 115);
            panel1.TabIndex = 2;
            // 
            // pnlJumlah1
            // 
            pnlJumlah1.BackColor = Color.White;
            pnlJumlah1.BorderStyle = BorderStyle.FixedSingle;
            pnlJumlah1.Controls.Add(btnTambah1);
            pnlJumlah1.Controls.Add(lblJumlah1);
            pnlJumlah1.Controls.Add(btnKurang1);
            pnlJumlah1.Location = new Point(1047, 26);
            pnlJumlah1.Name = "pnlJumlah1";
            pnlJumlah1.Size = new Size(180, 69);
            pnlJumlah1.TabIndex = 5;
            // 
            // btnTambah1
            // 
            btnTambah1.BackColor = Color.White;
            btnTambah1.FlatAppearance.BorderSize = 0;
            btnTambah1.FlatStyle = FlatStyle.Flat;
            btnTambah1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnTambah1.Location = new Point(115, 14);
            btnTambah1.Name = "btnTambah1";
            btnTambah1.Size = new Size(48, 37);
            btnTambah1.TabIndex = 7;
            btnTambah1.Text = "+";
            btnTambah1.UseVisualStyleBackColor = false;
            btnTambah1.Click += button2_Click;
            // 
            // lblJumlah1
            // 
            lblJumlah1.AutoSize = true;
            lblJumlah1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblJumlah1.Location = new Point(87, 20);
            lblJumlah1.Name = "lblJumlah1";
            lblJumlah1.Size = new Size(22, 25);
            lblJumlah1.TabIndex = 0;
            lblJumlah1.Text = "1";
            lblJumlah1.TextAlign = ContentAlignment.MiddleCenter;
            lblJumlah1.Click += lblJumlah1_Click;
            // 
            // btnKurang1
            // 
            btnKurang1.BackColor = Color.White;
            btnKurang1.FlatAppearance.BorderSize = 0;
            btnKurang1.FlatStyle = FlatStyle.Flat;
            btnKurang1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnKurang1.Location = new Point(29, 14);
            btnKurang1.Name = "btnKurang1";
            btnKurang1.Size = new Size(52, 37);
            btnKurang1.TabIndex = 6;
            btnKurang1.Text = "-";
            btnKurang1.UseVisualStyleBackColor = false;
            btnKurang1.Click += btnKurang1_Click;
            // 
            // lblHarga1
            // 
            lblHarga1.AutoSize = true;
            lblHarga1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHarga1.ForeColor = Color.DarkOrange;
            lblHarga1.Location = new Point(385, 63);
            lblHarga1.Name = "lblHarga1";
            lblHarga1.Size = new Size(122, 32);
            lblHarga1.TabIndex = 4;
            lblHarga1.Text = "Rp25.000";
            // 
            // lblNamaIkan1
            // 
            lblNamaIkan1.AutoSize = true;
            lblNamaIkan1.BackColor = Color.Transparent;
            lblNamaIkan1.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNamaIkan1.ForeColor = Color.DarkSlateGray;
            lblNamaIkan1.Location = new Point(376, 18);
            lblNamaIkan1.Name = "lblNamaIkan1";
            lblNamaIkan1.Size = new Size(215, 40);
            lblNamaIkan1.TabIndex = 3;
            lblNamaIkan1.Text = "Cupang Hitam";
            lblNamaIkan1.Click += lblNamaIkan1_Click;
            // 
            // btnFotoIkan1
            // 
            btnFotoIkan1.Location = new Point(193, 18);
            btnFotoIkan1.Name = "btnFotoIkan1";
            btnFotoIkan1.Size = new Size(123, 89);
            btnFotoIkan1.TabIndex = 1;
            btnFotoIkan1.Text = "button1";
            btnFotoIkan1.UseVisualStyleBackColor = true;
            // 
            // chkPilih1
            // 
            chkPilih1.Appearance = Appearance.Button;
            chkPilih1.BackColor = Color.Gainsboro;
            chkPilih1.FlatAppearance.BorderSize = 0;
            chkPilih1.FlatAppearance.CheckedBackColor = Color.Silver;
            chkPilih1.FlatAppearance.MouseDownBackColor = Color.Gainsboro;
            chkPilih1.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            chkPilih1.Location = new Point(35, 40);
            chkPilih1.Name = "chkPilih1";
            chkPilih1.Size = new Size(32, 32);
            chkPilih1.TabIndex = 0;
            chkPilih1.UseVisualStyleBackColor = false;
            chkPilih1.CheckedChanged += chkPilih1_CheckedChanged;
            // 
            // panel2
            // 
            panel2.BackColor = Color.WhiteSmoke;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(panel3);
            panel2.Controls.Add(lblHarga2);
            panel2.Controls.Add(lblNamaIkan2);
            panel2.Controls.Add(btnFotoIkan2);
            panel2.Controls.Add(chkPilih2);
            panel2.Location = new Point(569, 312);
            panel2.Name = "panel2";
            panel2.Size = new Size(1299, 115);
            panel2.TabIndex = 3;
            // 
            // panel3
            // 
            panel3.BackColor = Color.White;
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(btnTambah2);
            panel3.Controls.Add(lblJumlah2);
            panel3.Controls.Add(btnKurang2);
            panel3.Location = new Point(1047, 26);
            panel3.Name = "panel3";
            panel3.Size = new Size(180, 69);
            panel3.TabIndex = 5;
            // 
            // btnTambah2
            // 
            btnTambah2.BackColor = Color.White;
            btnTambah2.FlatAppearance.BorderSize = 0;
            btnTambah2.FlatStyle = FlatStyle.Flat;
            btnTambah2.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnTambah2.Location = new Point(115, 14);
            btnTambah2.Name = "btnTambah2";
            btnTambah2.Size = new Size(48, 37);
            btnTambah2.TabIndex = 7;
            btnTambah2.Text = "+";
            btnTambah2.UseVisualStyleBackColor = false;
            // 
            // lblJumlah2
            // 
            lblJumlah2.AutoSize = true;
            lblJumlah2.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblJumlah2.Location = new Point(88, 20);
            lblJumlah2.Name = "lblJumlah2";
            lblJumlah2.Size = new Size(22, 25);
            lblJumlah2.TabIndex = 0;
            lblJumlah2.Text = "1";
            lblJumlah2.TextAlign = ContentAlignment.MiddleCenter;
            lblJumlah2.Click += label1_Click_1;
            // 
            // btnKurang2
            // 
            btnKurang2.BackColor = Color.White;
            btnKurang2.FlatAppearance.BorderSize = 0;
            btnKurang2.FlatStyle = FlatStyle.Flat;
            btnKurang2.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnKurang2.Location = new Point(29, 14);
            btnKurang2.Name = "btnKurang2";
            btnKurang2.Size = new Size(52, 37);
            btnKurang2.TabIndex = 6;
            btnKurang2.Text = "-";
            btnKurang2.UseVisualStyleBackColor = false;
            // 
            // lblHarga2
            // 
            lblHarga2.AutoSize = true;
            lblHarga2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHarga2.ForeColor = Color.DarkOrange;
            lblHarga2.Location = new Point(385, 63);
            lblHarga2.Name = "lblHarga2";
            lblHarga2.Size = new Size(122, 32);
            lblHarga2.TabIndex = 4;
            lblHarga2.Text = "Rp25.000";
            // 
            // lblNamaIkan2
            // 
            lblNamaIkan2.AutoSize = true;
            lblNamaIkan2.BackColor = Color.Transparent;
            lblNamaIkan2.Font = new Font("Segoe UI", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNamaIkan2.ForeColor = Color.DarkSlateGray;
            lblNamaIkan2.Location = new Point(376, 18);
            lblNamaIkan2.Name = "lblNamaIkan2";
            lblNamaIkan2.Size = new Size(215, 40);
            lblNamaIkan2.TabIndex = 3;
            lblNamaIkan2.Text = "Cupang Hitam";
            // 
            // btnFotoIkan2
            // 
            btnFotoIkan2.Location = new Point(193, 18);
            btnFotoIkan2.Name = "btnFotoIkan2";
            btnFotoIkan2.Size = new Size(123, 89);
            btnFotoIkan2.TabIndex = 1;
            btnFotoIkan2.Text = "button1";
            btnFotoIkan2.UseVisualStyleBackColor = true;
            // 
            // chkPilih2
            // 
            chkPilih2.Appearance = Appearance.Button;
            chkPilih2.BackColor = Color.Gainsboro;
            chkPilih2.FlatAppearance.BorderSize = 0;
            chkPilih2.FlatAppearance.CheckedBackColor = Color.Silver;
            chkPilih2.FlatAppearance.MouseDownBackColor = Color.Gainsboro;
            chkPilih2.FlatAppearance.MouseOverBackColor = Color.Gainsboro;
            chkPilih2.Location = new Point(35, 40);
            chkPilih2.Name = "chkPilih2";
            chkPilih2.Size = new Size(32, 32);
            chkPilih2.TabIndex = 0;
            chkPilih2.UseVisualStyleBackColor = false;
            // 
            // lblJudul
            // 
            lblJudul.AutoSize = true;
            lblJudul.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblJudul.Location = new Point(569, 55);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(342, 86);
            lblJudul.TabIndex = 1;
            lblJudul.Text = "Keranjang";
            lblJudul.Click += label1_Click;
            // 
            // pnlRingkasan
            // 
            pnlRingkasan.BackColor = Color.White;
            pnlRingkasan.BorderStyle = BorderStyle.FixedSingle;
            pnlRingkasan.Controls.Add(lblLayananPengiriman);
            pnlRingkasan.Controls.Add(cmbLayananPengiriman);
            pnlRingkasan.Controls.Add(lblTotalHarga);
            pnlRingkasan.Controls.Add(lblNilaiTotal);
            pnlRingkasan.Controls.Add(btnCheckout);
            pnlRingkasan.Controls.Add(lblPratinjau);
            pnlRingkasan.Location = new Point(569, 466);
            pnlRingkasan.Name = "pnlRingkasan";
            pnlRingkasan.Size = new Size(1299, 200);
            pnlRingkasan.TabIndex = 4;
            // 
            // lblLayananPengiriman
            // 
            lblLayananPengiriman.AutoSize = true;
            lblLayananPengiriman.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblLayananPengiriman.Location = new Point(28, 24);
            lblLayananPengiriman.Name = "lblLayananPengiriman";
            lblLayananPengiriman.Size = new Size(167, 21);
            lblLayananPengiriman.TabIndex = 0;
            lblLayananPengiriman.Text = "Layanan Pengiriman";
            // 
            // cmbLayananPengiriman
            // 
            cmbLayananPengiriman.AccessibleName = "Layanan Pengiriman";
            cmbLayananPengiriman.Cursor = Cursors.Hand;
            cmbLayananPengiriman.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbLayananPengiriman.Font = new Font("Segoe UI", 12F);
            cmbLayananPengiriman.FormattingEnabled = true;
            cmbLayananPengiriman.Items.AddRange(new object[] { "Pilih layanan pengiriman", "Reguler (contoh)", "Ekspres (contoh)" });
            cmbLayananPengiriman.Location = new Point(28, 58);
            cmbLayananPengiriman.Name = "cmbLayananPengiriman";
            cmbLayananPengiriman.Size = new Size(440, 29);
            cmbLayananPengiriman.TabIndex = 0;
            cmbLayananPengiriman.SelectedIndexChanged += cmbLayananPengiriman_SelectedIndexChanged;
            // 
            // lblTotalHarga
            // 
            lblTotalHarga.AutoSize = true;
            lblTotalHarga.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotalHarga.Location = new Point(684, 24);
            lblTotalHarga.Name = "lblTotalHarga";
            lblTotalHarga.Size = new Size(98, 21);
            lblTotalHarga.TabIndex = 1;
            lblTotalHarga.Text = "Total Harga";
            // 
            // lblNilaiTotal
            // 
            lblNilaiTotal.AutoSize = true;
            lblNilaiTotal.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblNilaiTotal.ForeColor = Color.FromArgb(25, 55, 90);
            lblNilaiTotal.Location = new Point(684, 54);
            lblNilaiTotal.Name = "lblNilaiTotal";
            lblNilaiTotal.Size = new Size(214, 37);
            lblNilaiTotal.TabIndex = 2;
            lblNilaiTotal.Text = "Belum dihitung";
            lblNilaiTotal.Click += lblNilaiTotal_Click;
            // 
            // btnCheckout
            // 
            btnCheckout.BackColor = SystemColors.Control;
            btnCheckout.Enabled = false;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnCheckout.ForeColor = SystemColors.ControlText;
            btnCheckout.Location = new Point(1047, 48);
            btnCheckout.Name = "btnCheckout";
            btnCheckout.Size = new Size(222, 48);
            btnCheckout.TabIndex = 1;
            btnCheckout.Text = "Checkout";
            btnCheckout.UseVisualStyleBackColor = false;
            // 
            // lblPratinjau
            // 
            lblPratinjau.AutoSize = true;
            lblPratinjau.Font = new Font("Segoe UI", 10F);
            lblPratinjau.ForeColor = Color.FromArgb(55, 65, 81);
            lblPratinjau.Location = new Point(28, 135);
            lblPratinjau.Name = "lblPratinjau";
            lblPratinjau.Size = new Size(0, 19);
            lblPratinjau.TabIndex = 3;
            // 
            // Keranjang
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(1904, 1041);
            Controls.Add(pnlRingkasan);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(lblJudul);
            Controls.Add(sidebarCustomer1);
            Name = "Keranjang";
            Text = "Keranjang";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            pnlJumlah1.ResumeLayout(false);
            pnlJumlah1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            pnlRingkasan.ResumeLayout(false);
            pnlRingkasan.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private SidebarCustomer sidebarCustomer1;
        private Label lblJudul;
        private Panel panel1;
        private CheckBox chkPilih1;
        private Button btnFotoIkan1;
        private Label lblHarga1;
        private Label lblNamaIkan1;
        private Panel pnlJumlah1;
        private Button btnTambah1;
        private Button btnKurang1;
        private Label lblJumlah1;
        private Panel panel2;
        private Panel panel3;
        private Button btnTambah2;
        private Label lblJumlah2;
        private Button btnKurang2;
        private Label lblHarga2;
        private Label lblNamaIkan2;
        private Button btnFotoIkan2;
        private CheckBox chkPilih2;
        private Panel pnlRingkasan;
        private Label lblLayananPengiriman;
        private ComboBox cmbLayananPengiriman;
        private Label lblTotalHarga;
        private Label lblNilaiTotal;
        // TODO: Hubungkan Checkout saat logika transaksi dikerjakan.
        private Button btnCheckout;
        private Label lblPratinjau;
    }
}