namespace MyMyIwak.Views.Customer
{
    partial class Checkout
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
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle rowStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle altRowStyle = new DataGridViewCellStyle();
            lblKembali = new Label();
            lblHeader = new Label();
            lblPesanan = new Label();
            dgvItem = new DataGridView();
            colProduk = new DataGridViewTextBoxColumn();
            colHarga = new DataGridViewTextBoxColumn();
            colJumlah = new DataGridViewTextBoxColumn();
            colSubtotal = new DataGridViewTextBoxColumn();
            lblPengiriman = new Label();
            lblNama = new Label();
            txtNama = new TextBox();
            lblHp = new Label();
            txtHp = new TextBox();
            lblAlamat = new Label();
            txtAlamat = new TextBox();
            lblMetode = new Label();
            cmbMetode = new ComboBox();
            lblInfoBayar = new Label();
            pnlRingkasan = new Panel();
            lblRingkasan = new Label();
            lblSubT = new Label();
            lblSub = new Label();
            lblOngT = new Label();
            lblOng = new Label();
            lblTotT = new Label();
            lblTotal = new Label();
            btnBayar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvItem).BeginInit();
            pnlRingkasan.SuspendLayout();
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
            lblKembali.Size = new Size(70, 51);
            lblKembali.TabIndex = 0;
            lblKembali.Text = "\u2190";
            lblKembali.Click += lblKembali_Click;
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeader.Location = new Point(145, 38);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(380, 41);
            lblHeader.TabIndex = 1;
            lblHeader.Text = "Checkout / Pembayaran";
            // 
            // lblPesanan
            // 
            lblPesanan.AutoSize = true;
            lblPesanan.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPesanan.Location = new Point(100, 110);
            lblPesanan.Name = "lblPesanan";
            lblPesanan.Size = new Size(180, 25);
            lblPesanan.TabIndex = 2;
            lblPesanan.Text = "Ringkasan Pesanan";
            // 
            // dgvItem
            // 
            dgvItem.AllowUserToAddRows = false;
            dgvItem.AllowUserToDeleteRows = false;
            dgvItem.AllowUserToResizeRows = false;
            dgvItem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItem.BackgroundColor = Color.White;
            dgvItem.BorderStyle = BorderStyle.FixedSingle;
            dgvItem.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvItem.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.FromArgb(9, 85, 171);
            headerStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            headerStyle.ForeColor = Color.White;
            headerStyle.SelectionBackColor = Color.FromArgb(9, 85, 171);
            headerStyle.SelectionForeColor = Color.White;
            dgvItem.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvItem.ColumnHeadersHeight = 40;
            dgvItem.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvItem.Columns.AddRange(new DataGridViewColumn[] { colProduk, colHarga, colJumlah, colSubtotal });
            rowStyle.BackColor = Color.White;
            rowStyle.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rowStyle.ForeColor = Color.Black;
            rowStyle.SelectionBackColor = Color.FromArgb(225, 236, 248);
            rowStyle.SelectionForeColor = Color.Black;
            dgvItem.DefaultCellStyle = rowStyle;
            altRowStyle.BackColor = Color.FromArgb(243, 243, 243);
            dgvItem.AlternatingRowsDefaultCellStyle = altRowStyle;
            dgvItem.EnableHeadersVisualStyles = false;
            dgvItem.GridColor = Color.FromArgb(220, 226, 232);
            dgvItem.Location = new Point(100, 145);
            dgvItem.MultiSelect = false;
            dgvItem.Name = "dgvItem";
            dgvItem.ReadOnly = true;
            dgvItem.RowHeadersVisible = false;
            dgvItem.RowTemplate.Height = 38;
            dgvItem.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItem.Size = new Size(1000, 240);
            dgvItem.TabIndex = 3;
            // 
            // colProduk
            // 
            colProduk.FillWeight = 40F;
            colProduk.HeaderText = "Produk";
            colProduk.Name = "colProduk";
            colProduk.ReadOnly = true;
            // 
            // colHarga
            // 
            colHarga.FillWeight = 20F;
            colHarga.HeaderText = "Harga";
            colHarga.Name = "colHarga";
            colHarga.ReadOnly = true;
            // 
            // colJumlah
            // 
            colJumlah.FillWeight = 12F;
            colJumlah.HeaderText = "Jumlah";
            colJumlah.Name = "colJumlah";
            colJumlah.ReadOnly = true;
            // 
            // colSubtotal
            // 
            colSubtotal.FillWeight = 22F;
            colSubtotal.HeaderText = "Subtotal";
            colSubtotal.Name = "colSubtotal";
            colSubtotal.ReadOnly = true;
            // 
            // lblPengiriman
            // 
            lblPengiriman.AutoSize = true;
            lblPengiriman.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPengiriman.Location = new Point(100, 415);
            lblPengiriman.Name = "lblPengiriman";
            lblPengiriman.Size = new Size(190, 25);
            lblPengiriman.TabIndex = 4;
            lblPengiriman.Text = "Alamat Pengiriman";
            // 
            // lblNama
            // 
            lblNama.AutoSize = true;
            lblNama.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblNama.Location = new Point(100, 455);
            lblNama.Name = "lblNama";
            lblNama.Size = new Size(120, 20);
            lblNama.TabIndex = 5;
            lblNama.Text = "Nama Penerima";
            // 
            // txtNama
            // 
            txtNama.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtNama.Location = new Point(100, 480);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(480, 29);
            txtNama.TabIndex = 6;
            // 
            // lblHp
            // 
            lblHp.AutoSize = true;
            lblHp.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHp.Location = new Point(620, 455);
            lblHp.Name = "lblHp";
            lblHp.Size = new Size(60, 20);
            lblHp.TabIndex = 7;
            lblHp.Text = "No. HP";
            // 
            // txtHp
            // 
            txtHp.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtHp.Location = new Point(620, 480);
            txtHp.MaxLength = 15;
            txtHp.Name = "txtHp";
            txtHp.Size = new Size(480, 29);
            txtHp.TabIndex = 8;
            // 
            // lblAlamat
            // 
            lblAlamat.AutoSize = true;
            lblAlamat.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblAlamat.Location = new Point(100, 525);
            lblAlamat.Name = "lblAlamat";
            lblAlamat.Size = new Size(120, 20);
            lblAlamat.TabIndex = 9;
            lblAlamat.Text = "Alamat Lengkap";
            // 
            // txtAlamat
            // 
            txtAlamat.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtAlamat.Location = new Point(100, 550);
            txtAlamat.Multiline = true;
            txtAlamat.Name = "txtAlamat";
            txtAlamat.ScrollBars = ScrollBars.Vertical;
            txtAlamat.Size = new Size(1000, 80);
            txtAlamat.TabIndex = 10;
            // 
            // lblMetode
            // 
            lblMetode.AutoSize = true;
            lblMetode.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblMetode.Location = new Point(100, 660);
            lblMetode.Name = "lblMetode";
            lblMetode.Size = new Size(210, 25);
            lblMetode.TabIndex = 11;
            lblMetode.Text = "Metode Pembayaran";
            // 
            // cmbMetode
            // 
            cmbMetode.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMetode.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbMetode.FormattingEnabled = true;
            cmbMetode.Items.AddRange(new object[] { "Transfer Bank BCA", "Transfer Bank BRI", "QRIS", "Bayar di Tempat (COD)" });
            cmbMetode.Location = new Point(100, 700);
            cmbMetode.Name = "cmbMetode";
            cmbMetode.Size = new Size(480, 29);
            cmbMetode.TabIndex = 12;
            cmbMetode.SelectedIndexChanged += cmbMetode_SelectedIndexChanged;
            // 
            // lblInfoBayar
            // 
            lblInfoBayar.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblInfoBayar.ForeColor = Color.FromArgb(80, 80, 80);
            lblInfoBayar.Location = new Point(620, 700);
            lblInfoBayar.Name = "lblInfoBayar";
            lblInfoBayar.Size = new Size(480, 60);
            lblInfoBayar.TabIndex = 13;
            lblInfoBayar.Text = "Pilih metode pembayaran.";
            // 
            // pnlRingkasan
            // 
            pnlRingkasan.BackColor = Color.White;
            pnlRingkasan.BorderStyle = BorderStyle.FixedSingle;
            pnlRingkasan.Controls.Add(lblRingkasan);
            pnlRingkasan.Controls.Add(lblSubT);
            pnlRingkasan.Controls.Add(lblSub);
            pnlRingkasan.Controls.Add(lblOngT);
            pnlRingkasan.Controls.Add(lblOng);
            pnlRingkasan.Controls.Add(lblTotT);
            pnlRingkasan.Controls.Add(lblTotal);
            pnlRingkasan.Controls.Add(btnBayar);
            pnlRingkasan.Location = new Point(1180, 145);
            pnlRingkasan.Name = "pnlRingkasan";
            pnlRingkasan.Size = new Size(560, 400);
            pnlRingkasan.TabIndex = 14;
            // 
            // lblRingkasan
            // 
            lblRingkasan.AutoSize = true;
            lblRingkasan.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRingkasan.Location = new Point(30, 25);
            lblRingkasan.Name = "lblRingkasan";
            lblRingkasan.Size = new Size(190, 25);
            lblRingkasan.TabIndex = 0;
            lblRingkasan.Text = "Rincian Pembayaran";
            // 
            // lblSubT
            // 
            lblSubT.AutoSize = true;
            lblSubT.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubT.Location = new Point(30, 90);
            lblSubT.Name = "lblSubT";
            lblSubT.Size = new Size(70, 21);
            lblSubT.TabIndex = 1;
            lblSubT.Text = "Subtotal";
            // 
            // lblSub
            // 
            lblSub.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSub.Location = new Point(270, 90);
            lblSub.Name = "lblSub";
            lblSub.Size = new Size(260, 25);
            lblSub.TabIndex = 2;
            lblSub.Text = "Rp 0";
            lblSub.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblOngT
            // 
            lblOngT.AutoSize = true;
            lblOngT.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOngT.Location = new Point(30, 135);
            lblOngT.Name = "lblOngT";
            lblOngT.Size = new Size(110, 21);
            lblOngT.TabIndex = 3;
            lblOngT.Text = "Ongkos Kirim";
            // 
            // lblOng
            // 
            lblOng.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblOng.Location = new Point(270, 135);
            lblOng.Name = "lblOng";
            lblOng.Size = new Size(260, 25);
            lblOng.TabIndex = 4;
            lblOng.Text = "Rp 0";
            lblOng.TextAlign = ContentAlignment.MiddleRight;
            // 
            // lblTotT
            // 
            lblTotT.AutoSize = true;
            lblTotT.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotT.Location = new Point(30, 215);
            lblTotT.Name = "lblTotT";
            lblTotT.Size = new Size(60, 25);
            lblTotT.TabIndex = 5;
            lblTotT.Text = "Total";
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTotal.ForeColor = Color.FromArgb(255, 115, 20);
            lblTotal.Location = new Point(200, 205);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(330, 40);
            lblTotal.TabIndex = 6;
            lblTotal.Text = "Rp 0";
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnBayar
            // 
            btnBayar.BackColor = Color.FromArgb(196, 66, 12);
            btnBayar.Cursor = Cursors.Hand;
            btnBayar.FlatAppearance.BorderSize = 0;
            btnBayar.FlatStyle = FlatStyle.Flat;
            btnBayar.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBayar.ForeColor = Color.White;
            btnBayar.Location = new Point(30, 300);
            btnBayar.Name = "btnBayar";
            btnBayar.Size = new Size(500, 55);
            btnBayar.TabIndex = 7;
            btnBayar.Text = "Bayar Sekarang";
            btnBayar.UseVisualStyleBackColor = false;
            btnBayar.Click += btnBayar_Click;
            // 
            // Checkout
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1904, 1041);
            Controls.Add(pnlRingkasan);
            Controls.Add(lblInfoBayar);
            Controls.Add(cmbMetode);
            Controls.Add(lblMetode);
            Controls.Add(txtAlamat);
            Controls.Add(lblAlamat);
            Controls.Add(txtHp);
            Controls.Add(lblHp);
            Controls.Add(txtNama);
            Controls.Add(lblNama);
            Controls.Add(lblPengiriman);
            Controls.Add(dgvItem);
            Controls.Add(lblPesanan);
            Controls.Add(lblHeader);
            Controls.Add(lblKembali);
            Name = "Checkout";
            Text = "Checkout";
            ((System.ComponentModel.ISupportInitialize)dgvItem).EndInit();
            pnlRingkasan.ResumeLayout(false);
            pnlRingkasan.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblKembali;
        private Label lblHeader;
        private Label lblPesanan;
        private DataGridView dgvItem;
        private DataGridViewTextBoxColumn colProduk;
        private DataGridViewTextBoxColumn colHarga;
        private DataGridViewTextBoxColumn colJumlah;
        private DataGridViewTextBoxColumn colSubtotal;
        private Label lblPengiriman;
        private Label lblNama;
        private TextBox txtNama;
        private Label lblHp;
        private TextBox txtHp;
        private Label lblAlamat;
        private TextBox txtAlamat;
        private Label lblMetode;
        private ComboBox cmbMetode;
        private Label lblInfoBayar;
        private Panel pnlRingkasan;
        private Label lblRingkasan;
        private Label lblSubT;
        private Label lblSub;
        private Label lblOngT;
        private Label lblOng;
        private Label lblTotT;
        private Label lblTotal;
        private Button btnBayar;
    }
}