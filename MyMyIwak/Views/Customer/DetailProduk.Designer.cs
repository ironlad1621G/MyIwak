namespace MyMyIwak.Views.Customer
{
    partial class DetailProduk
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DetailProduk));
            lblKembali = new Label();
            lblHeader = new Label();
            pnlFoto = new Panel();
            lblNama = new Label();
            lblHarga = new Label();
            lblUmurT = new Label();
            lblStokT = new Label();
            lblDeskT = new Label();
            lblUmur = new Label();
            lblStok = new Label();
            lblDesk = new Label();
            lblJumlah = new Label();
            pnlQty = new Panel();
            btnMin = new Button();
            lblQty = new Label();
            btnPlus = new Button();
            btnKeranjang = new Button();
            pnlQty.SuspendLayout();
            SuspendLayout();
            // 
            // lblKembali
            // 
            lblKembali.AutoSize = true;
            lblKembali.Cursor = Cursors.Hand;
            lblKembali.Font = new Font("Segoe UI", 28F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblKembali.ForeColor = Color.FromArgb(255, 115, 20);
            lblKembali.Location = new Point(70, 30);
            lblKembali.Name = "lblKembali";
            lblKembali.Size = new Size(55, 51);
            lblKembali.TabIndex = 0;
            lblKembali.Text = "←";
            lblKembali.Click += lblKembali_Click;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeader.Location = new Point(145, 38);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(212, 41);
            lblHeader.TabIndex = 1;
            lblHeader.Text = "Detail Produk";
            // 
            // pnlFoto
            // 
            pnlFoto.BackgroundImage = (Image)resources.GetObject("pnlFoto.BackgroundImage");
            pnlFoto.BackgroundImageLayout = ImageLayout.Stretch;
            pnlFoto.BorderStyle = BorderStyle.FixedSingle;
            pnlFoto.Location = new Point(100, 120);
            pnlFoto.Name = "pnlFoto";
            pnlFoto.Size = new Size(440, 340);
            pnlFoto.TabIndex = 2;
            // 
            // lblNama
            // 
            lblNama.AutoSize = true;
            lblNama.Font = new Font("Segoe UI", 30F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblNama.Location = new Point(640, 115);
            lblNama.Name = "lblNama";
            lblNama.Size = new Size(348, 54);
            lblNama.TabIndex = 3;
            lblNama.Text = "Ikan Cupang Biru";
            // 
            // lblHarga
            // 
            lblHarga.AutoSize = true;
            lblHarga.Font = new Font("Segoe UI", 26F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHarga.ForeColor = Color.FromArgb(255, 115, 20);
            lblHarga.Location = new Point(640, 200);
            lblHarga.Name = "lblHarga";
            lblHarga.Size = new Size(174, 47);
            lblHarga.TabIndex = 4;
            lblHarga.Text = "Rp25.000";
            // 
            // lblUmurT
            // 
            lblUmurT.AutoSize = true;
            lblUmurT.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUmurT.Location = new Point(640, 280);
            lblUmurT.Name = "lblUmurT";
            lblUmurT.Size = new Size(56, 25);
            lblUmurT.TabIndex = 5;
            lblUmurT.Text = "Umur";
            // 
            // lblStokT
            // 
            lblStokT.AutoSize = true;
            lblStokT.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStokT.Location = new Point(640, 315);
            lblStokT.Name = "lblStokT";
            lblStokT.Size = new Size(47, 25);
            lblStokT.TabIndex = 6;
            lblStokT.Text = "Stok";
            // 
            // lblDeskT
            // 
            lblDeskT.AutoSize = true;
            lblDeskT.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDeskT.Location = new Point(640, 350);
            lblDeskT.Name = "lblDeskT";
            lblDeskT.Size = new Size(84, 25);
            lblDeskT.TabIndex = 7;
            lblDeskT.Text = "Deskripsi";
            // 
            // lblUmur
            // 
            lblUmur.AutoSize = true;
            lblUmur.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblUmur.Location = new Point(770, 280);
            lblUmur.Name = "lblUmur";
            lblUmur.Size = new Size(80, 25);
            lblUmur.TabIndex = 8;
            lblUmur.Text = ": 3 bulan";
            // 
            // lblStok
            // 
            lblStok.AutoSize = true;
            lblStok.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblStok.Location = new Point(770, 315);
            lblStok.Name = "lblStok";
            lblStok.Size = new Size(41, 25);
            lblStok.TabIndex = 9;
            lblStok.Text = ": 10";
            // 
            // lblDesk
            // 
            lblDesk.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDesk.Location = new Point(770, 350);
            lblDesk.Name = "lblDesk";
            lblDesk.Size = new Size(480, 90);
            lblDesk.TabIndex = 10;
            lblDesk.Text = "Ikan Cupang Warnanya Biru dan Bagus";
            // 
            // lblJumlah
            // 
            lblJumlah.AutoSize = true;
            lblJumlah.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblJumlah.Location = new Point(640, 480);
            lblJumlah.Name = "lblJumlah";
            lblJumlah.Size = new Size(67, 25);
            lblJumlah.TabIndex = 11;
            lblJumlah.Text = "Jumlah";
            // 
            // pnlQty
            // 
            pnlQty.BorderStyle = BorderStyle.FixedSingle;
            pnlQty.Controls.Add(btnMin);
            pnlQty.Controls.Add(lblQty);
            pnlQty.Controls.Add(btnPlus);
            pnlQty.Location = new Point(790, 470);
            pnlQty.Name = "pnlQty";
            pnlQty.Size = new Size(130, 46);
            pnlQty.TabIndex = 12;
            // 
            // btnMin
            // 
            btnMin.Cursor = Cursors.Hand;
            btnMin.FlatAppearance.BorderSize = 0;
            btnMin.FlatStyle = FlatStyle.Flat;
            btnMin.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnMin.Location = new Point(2, 4);
            btnMin.Name = "btnMin";
            btnMin.Size = new Size(34, 36);
            btnMin.TabIndex = 0;
            btnMin.Text = "-";
            btnMin.UseVisualStyleBackColor = true;
            btnMin.Click += btnMin_Click;
            // 
            // lblQty
            // 
            lblQty.Font = new Font("Segoe UI", 13F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblQty.Location = new Point(38, 8);
            lblQty.Name = "lblQty";
            lblQty.Size = new Size(50, 28);
            lblQty.TabIndex = 1;
            lblQty.Text = "1";
            lblQty.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btnPlus
            // 
            btnPlus.Cursor = Cursors.Hand;
            btnPlus.FlatAppearance.BorderSize = 0;
            btnPlus.FlatStyle = FlatStyle.Flat;
            btnPlus.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnPlus.Location = new Point(90, 4);
            btnPlus.Name = "btnPlus";
            btnPlus.Size = new Size(34, 36);
            btnPlus.TabIndex = 2;
            btnPlus.Text = "+";
            btnPlus.UseVisualStyleBackColor = true;
            btnPlus.Click += btnPlus_Click;
            // 
            // btnKeranjang
            // 
            btnKeranjang.BackColor = Color.FromArgb(196, 66, 12);
            btnKeranjang.Cursor = Cursors.Hand;
            btnKeranjang.FlatAppearance.BorderSize = 0;
            btnKeranjang.FlatStyle = FlatStyle.Flat;
            btnKeranjang.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnKeranjang.ForeColor = Color.White;
            btnKeranjang.Location = new Point(640, 545);
            btnKeranjang.Name = "btnKeranjang";
            btnKeranjang.Size = new Size(480, 50);
            btnKeranjang.TabIndex = 13;
            btnKeranjang.Text = "+ Tambah ke Keranjang";
            btnKeranjang.UseVisualStyleBackColor = false;
            btnKeranjang.Click += btnKeranjang_Click;
            // 
            // DetailProduk
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1904, 1041);
            Controls.Add(btnKeranjang);
            Controls.Add(pnlQty);
            Controls.Add(lblJumlah);
            Controls.Add(lblDesk);
            Controls.Add(lblStok);
            Controls.Add(lblUmur);
            Controls.Add(lblDeskT);
            Controls.Add(lblStokT);
            Controls.Add(lblUmurT);
            Controls.Add(lblHarga);
            Controls.Add(lblNama);
            Controls.Add(pnlFoto);
            Controls.Add(lblHeader);
            Controls.Add(lblKembali);
            Name = "DetailProduk";
            Text = "Detail Produk";
            pnlQty.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKembali;
        private Label lblHeader;
        private Panel pnlFoto;
        private Label lblNama;
        private Label lblHarga;
        private Label lblUmurT;
        private Label lblStokT;
        private Label lblDeskT;
        private Label lblUmur;
        private Label lblStok;
        private Label lblDesk;
        private Label lblJumlah;
        private Panel pnlQty;
        private Button btnMin;
        private Label lblQty;
        private Button btnPlus;
        private Button btnKeranjang;
    }
}