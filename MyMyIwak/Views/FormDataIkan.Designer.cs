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
            lblPratinjau = new Label();
            btnSimpan = new Button();
            btnBatal = new Button();
            ((System.ComponentModel.ISupportInitialize)numUmur).BeginInit();
            SuspendLayout();
            //
            // lblJenis
            //
            lblJenis.AutoSize = true;
            lblJenis.Location = new Point(28, 24);
            lblJenis.Text = "Jenis Ikan";
            //
            // txtJenis
            //
            txtJenis.AccessibleName = "Jenis Ikan";
            txtJenis.Location = new Point(28, 48);
            txtJenis.Name = "txtJenis";
            txtJenis.Size = new Size(364, 27);
            txtJenis.TabIndex = 0;
            //
            // lblWarna
            //
            lblWarna.AutoSize = true;
            lblWarna.Location = new Point(28, 92);
            lblWarna.Text = "Warna Ikan";
            //
            // txtWarna
            //
            txtWarna.AccessibleName = "Warna Ikan";
            txtWarna.Location = new Point(28, 116);
            txtWarna.Name = "txtWarna";
            txtWarna.Size = new Size(364, 27);
            txtWarna.TabIndex = 1;
            //
            // lblStok
            //
            lblStok.AutoSize = true;
            lblStok.Location = new Point(28, 160);
            lblStok.Text = "Stok Ikan";
            //
            // txtStok
            //
            txtStok.AccessibleName = "Stok Ikan";
            txtStok.Location = new Point(28, 184);
            txtStok.Name = "txtStok";
            txtStok.Size = new Size(364, 27);
            txtStok.TabIndex = 2;
            //
            // lblHarga
            //
            lblHarga.AutoSize = true;
            lblHarga.Location = new Point(28, 228);
            lblHarga.Text = "Harga Ikan (Rp)";
            //
            // txtHarga
            //
            txtHarga.AccessibleName = "Harga Ikan";
            txtHarga.Location = new Point(28, 252);
            txtHarga.Name = "txtHarga";
            txtHarga.Size = new Size(364, 27);
            txtHarga.TabIndex = 3;
            //
            // lblUmur
            //
            lblUmur.AutoSize = true;
            lblUmur.Location = new Point(28, 296);
            lblUmur.Text = "Umur (bulan)";
            //
            // numUmur
            //
            numUmur.AccessibleName = "Umur dalam bulan";
            numUmur.Location = new Point(28, 320);
            numUmur.Maximum = 1200;
            numUmur.Name = "numUmur";
            numUmur.Size = new Size(364, 27);
            numUmur.TabIndex = 4;
            //
            // lblDeskripsi
            //
            lblDeskripsi.AutoSize = true;
            lblDeskripsi.Location = new Point(28, 364);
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
            // lblPratinjau
            //
            lblPratinjau.Location = new Point(28, 484);
            lblPratinjau.Name = "lblPratinjau";
            lblPratinjau.Size = new Size(364, 44);
            lblPratinjau.Text = "Desain saja: Umur dan Deskripsi belum disimpan.";
            //
            // btnSimpan
            //
            btnSimpan.BackColor = Color.FromArgb(25, 55, 90);
            btnSimpan.Cursor = Cursors.Hand;
            btnSimpan.Enabled = false;
            btnSimpan.FlatStyle = FlatStyle.Flat;
            btnSimpan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSimpan.ForeColor = Color.White;
            btnSimpan.Location = new Point(184, 544);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(100, 44);
            btnSimpan.TabIndex = 6;
            btnSimpan.Text = "Simpan";
            btnSimpan.UseVisualStyleBackColor = false;
            //
            // btnBatal
            //
            btnBatal.Cursor = Cursors.Hand;
            btnBatal.DialogResult = DialogResult.Cancel;
            btnBatal.Location = new Point(292, 544);
            btnBatal.Name = "btnBatal";
            btnBatal.Size = new Size(100, 44);
            btnBatal.TabIndex = 7;
            btnBatal.Text = "Batal";
            //
            // FormDataIkan
            //
            AcceptButton = btnSimpan;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(248, 250, 252);
            CancelButton = btnBatal;
            ClientSize = new Size(420, 616);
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
            Controls.Add(lblPratinjau);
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
        private Label lblPratinjau;
        internal TextBox txtJenis;
        internal TextBox txtWarna;
        internal TextBox txtStok;
        internal TextBox txtHarga;
        // TODO: Hubungkan Umur dan Deskripsi saat penyimpanan ikan dikerjakan.
        internal NumericUpDown numUmur;
        internal TextBox txtDeskripsi;
        internal Button btnSimpan;
        private Button btnBatal;
    }
}
