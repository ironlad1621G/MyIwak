namespace MyMyIwak.Views
{
    partial class FormDataIkan
    {
        private void InitializeComponent()
        {
            lblJenis = new Label();
            txtJenis = new TextBox();
            lblWarna = new Label();
            txtWarna = new TextBox();
            lblStok = new Label();
            txtStok = new TextBox();
            lblHarga = new Label();
            txtHarga = new TextBox();
            lblUmur = new Label();
            numUmur = new NumericUpDown();
            lblDeskripsi = new Label();
            txtDeskripsi = new TextBox();
            lblFoto = new Label();
            btnPilihFoto = new Button();
            lblNamaFoto = new Label();
            btnSimpan = new Button();
            btnBatal = new Button();
            ((System.ComponentModel.ISupportInitialize)numUmur).BeginInit();
            SuspendLayout();
            // 
            // lblJenis
            // 
            lblJenis.AutoSize = true;
            lblJenis.Location = new Point(28, 24);
            lblJenis.Name = "lblJenis";
            lblJenis.Size = new Size(68, 19);
            lblJenis.TabIndex = 0;
            lblJenis.Text = "Jenis Ikan";
            // 
            // txtJenis
            // 
            txtJenis.AccessibleName = "Jenis Ikan";
            txtJenis.Location = new Point(28, 48);
            txtJenis.Name = "txtJenis";
            txtJenis.Size = new Size(364, 25);
            txtJenis.TabIndex = 0;
            txtJenis.TextChanged += txtJenis_TextChanged;
            // 
            // lblWarna
            // 
            lblWarna.AutoSize = true;
            lblWarna.Location = new Point(28, 92);
            lblWarna.Name = "lblWarna";
            lblWarna.Size = new Size(78, 19);
            lblWarna.TabIndex = 1;
            lblWarna.Text = "Warna Ikan";
            // 
            // txtWarna
            // 
            txtWarna.AccessibleName = "Warna Ikan";
            txtWarna.Location = new Point(28, 116);
            txtWarna.Name = "txtWarna";
            txtWarna.Size = new Size(364, 25);
            txtWarna.TabIndex = 1;
            // 
            // lblStok
            // 
            lblStok.AutoSize = true;
            lblStok.Location = new Point(28, 160);
            lblStok.Name = "lblStok";
            lblStok.Size = new Size(66, 19);
            lblStok.TabIndex = 2;
            lblStok.Text = "Stok Ikan";
            // 
            // txtStok
            // 
            txtStok.AccessibleName = "Stok Ikan";
            txtStok.Location = new Point(28, 184);
            txtStok.Name = "txtStok";
            txtStok.Size = new Size(364, 25);
            txtStok.TabIndex = 2;
            // 
            // lblHarga
            // 
            lblHarga.AutoSize = true;
            lblHarga.Location = new Point(28, 228);
            lblHarga.Name = "lblHarga";
            lblHarga.Size = new Size(104, 19);
            lblHarga.TabIndex = 3;
            lblHarga.Text = "Harga Ikan (Rp)";
            // 
            // txtHarga
            // 
            txtHarga.AccessibleName = "Harga Ikan";
            txtHarga.Location = new Point(28, 252);
            txtHarga.Name = "txtHarga";
            txtHarga.Size = new Size(364, 25);
            txtHarga.TabIndex = 3;
            // 
            // lblUmur
            // 
            lblUmur.AutoSize = true;
            lblUmur.Location = new Point(28, 296);
            lblUmur.Name = "lblUmur";
            lblUmur.Size = new Size(90, 19);
            lblUmur.TabIndex = 4;
            lblUmur.Text = "Umur (bulan)";
            // 
            // numUmur
            // 
            numUmur.AccessibleName = "Umur dalam bulan";
            numUmur.Location = new Point(28, 320);
            numUmur.Maximum = new decimal(new int[] { 1200, 0, 0, 0 });
            numUmur.Name = "numUmur";
            numUmur.Size = new Size(364, 25);
            numUmur.TabIndex = 4;
            // 
            // lblDeskripsi
            // 
            lblDeskripsi.AutoSize = true;
            lblDeskripsi.Location = new Point(28, 364);
            lblDeskripsi.Name = "lblDeskripsi";
            lblDeskripsi.Size = new Size(64, 19);
            lblDeskripsi.TabIndex = 5;
            lblDeskripsi.Text = "Deskripsi";
            // 
            // txtDeskripsi
            // 
            txtDeskripsi.AcceptsReturn = true;
            txtDeskripsi.AccessibleName = "Deskripsi";
            txtDeskripsi.Location = new Point(28, 388);
            txtDeskripsi.Multiline = true;
            txtDeskripsi.Name = "txtDeskripsi";
            txtDeskripsi.ScrollBars = ScrollBars.Vertical;
            txtDeskripsi.Size = new Size(364, 80);
            txtDeskripsi.TabIndex = 5;
            // 
            // lblFoto
            // 
            lblFoto.AutoSize = true;
            lblFoto.Location = new Point(28, 482);
            lblFoto.Name = "lblFoto";
            lblFoto.Size = new Size(67, 19);
            lblFoto.TabIndex = 6;
            lblFoto.Text = "Foto Ikan";
            // 
            // btnPilihFoto
            // 
            btnPilihFoto.Cursor = Cursors.Hand;
            btnPilihFoto.FlatStyle = FlatStyle.Flat;
            btnPilihFoto.Location = new Point(28, 508);
            btnPilihFoto.Name = "btnPilihFoto";
            btnPilihFoto.Size = new Size(110, 34);
            btnPilihFoto.TabIndex = 6;
            btnPilihFoto.Text = "Pilih Foto";
            btnPilihFoto.UseVisualStyleBackColor = true;
            btnPilihFoto.Click += btnPilihFoto_Click_1;
            // 
            // lblNamaFoto
            // 
            lblNamaFoto.AutoEllipsis = true;
            lblNamaFoto.ForeColor = Color.FromArgb(90, 105, 120);
            lblNamaFoto.Location = new Point(146, 514);
            lblNamaFoto.Name = "lblNamaFoto";
            lblNamaFoto.Size = new Size(246, 24);
            lblNamaFoto.TabIndex = 7;
            lblNamaFoto.Text = "Belum ada foto dipilih";
            // 
            // btnSimpan
            // 
            btnSimpan.BackColor = Color.FromArgb(25, 55, 90);
            btnSimpan.Cursor = Cursors.Hand;
            btnSimpan.Enabled = false;
            btnSimpan.FlatStyle = FlatStyle.Flat;
            btnSimpan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSimpan.ForeColor = Color.White;
            btnSimpan.Location = new Point(184, 656);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(100, 44);
            btnSimpan.TabIndex = 9;
            btnSimpan.Text = "Simpan";
            btnSimpan.UseVisualStyleBackColor = false;
            btnSimpan.Click += btnSimpan_Click;
            // 
            // btnBatal
            // 
            btnBatal.Cursor = Cursors.Hand;
            btnBatal.DialogResult = DialogResult.Cancel;
            btnBatal.Location = new Point(292, 656);
            btnBatal.Name = "btnBatal";
            btnBatal.Size = new Size(100, 44);
            btnBatal.TabIndex = 10;
            btnBatal.Text = "Batal";
            btnBatal.Click += btnBatal_Click;
            // 
            // FormDataIkan
            // 
            AcceptButton = btnSimpan;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(248, 250, 252);
            CancelButton = btnBatal;
            ClientSize = new Size(420, 724);
            Controls.Add(lblJenis);
            Controls.Add(txtJenis);
            Controls.Add(lblWarna);
            Controls.Add(txtWarna);
            Controls.Add(lblStok);
            Controls.Add(txtStok);
            Controls.Add(lblHarga);
            Controls.Add(txtHarga);
            Controls.Add(lblUmur);
            Controls.Add(numUmur);
            Controls.Add(lblDeskripsi);
            Controls.Add(txtDeskripsi);
            Controls.Add(lblFoto);
            Controls.Add(btnPilihFoto);
            Controls.Add(lblNamaFoto);
            Controls.Add(btnSimpan);
            Controls.Add(btnBatal);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(35, 48, 65);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormDataIkan";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Tambah Data Ikan";
            ((System.ComponentModel.ISupportInitialize)numUmur).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblJenis;
        private Label lblWarna;
        private Label lblStok;
        private Label lblHarga;
        private Label lblUmur;
        private Label lblDeskripsi;
        private Label lblFoto;
        internal TextBox txtJenis;
        internal TextBox txtWarna;
        internal TextBox txtStok;
        internal TextBox txtHarga;
        internal NumericUpDown numUmur;
        internal TextBox txtDeskripsi;
        internal Button btnPilihFoto;
        internal Label lblNamaFoto;
        internal Button btnSimpan;
        private Button btnBatal;
    }
}
