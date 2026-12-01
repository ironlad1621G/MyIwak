namespace MyMyIwak.Views.Owner
{
    partial class FormTambahAkunAdmin
    {
        private void InitializeComponent()
        {
            lblNamaLengkap = new Label();
            txtNamaLengkap = new TextBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblTelepon = new Label();
            txtTelepon = new TextBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
            lblAlamat = new Label();
            txtAlamat = new TextBox();
            btnSimpan = new Button();
            btnBatal = new Button();
            SuspendLayout();
            // 
            // lblNamaLengkap
            // 
            lblNamaLengkap.AutoSize = true;
            lblNamaLengkap.Location = new Point(28, 24);
            lblNamaLengkap.Name = "lblNamaLengkap";
            lblNamaLengkap.Size = new Size(101, 19);
            lblNamaLengkap.TabIndex = 0;
            lblNamaLengkap.Text = "Nama Lengkap";
            // 
            // txtNamaLengkap
            // 
            txtNamaLengkap.AccessibleName = "Nama Lengkap";
            txtNamaLengkap.Location = new Point(28, 48);
            txtNamaLengkap.Name = "txtNamaLengkap";
            txtNamaLengkap.Size = new Size(364, 25);
            txtNamaLengkap.TabIndex = 0;
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Location = new Point(28, 92);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(71, 19);
            lblUsername.TabIndex = 1;
            lblUsername.Text = "Username";
            // 
            // txtUsername
            // 
            txtUsername.AccessibleName = "Username";
            txtUsername.Location = new Point(28, 116);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(364, 25);
            txtUsername.TabIndex = 1;
            // 
            // lblTelepon
            // 
            lblTelepon.AutoSize = true;
            lblTelepon.Location = new Point(28, 160);
            lblTelepon.Name = "lblTelepon";
            lblTelepon.Size = new Size(78, 19);
            lblTelepon.TabIndex = 2;
            lblTelepon.Text = "No Telepon";
            // 
            // txtTelepon
            // 
            txtTelepon.AccessibleName = "No Telepon";
            txtTelepon.Location = new Point(28, 184);
            txtTelepon.Name = "txtTelepon";
            txtTelepon.Size = new Size(364, 25);
            txtTelepon.TabIndex = 2;
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(28, 228);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(67, 19);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.AccessibleName = "Password";
            txtPassword.Location = new Point(28, 252);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(364, 25);
            txtPassword.TabIndex = 3;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblAlamat
            // 
            lblAlamat.AutoSize = true;
            lblAlamat.Location = new Point(28, 296);
            lblAlamat.Name = "lblAlamat";
            lblAlamat.Size = new Size(52, 19);
            lblAlamat.TabIndex = 4;
            lblAlamat.Text = "Alamat";
            // 
            // txtAlamat
            // 
            txtAlamat.AcceptsReturn = true;
            txtAlamat.AccessibleName = "Alamat";
            txtAlamat.Location = new Point(28, 320);
            txtAlamat.Multiline = true;
            txtAlamat.Name = "txtAlamat";
            txtAlamat.ScrollBars = ScrollBars.Vertical;
            txtAlamat.Size = new Size(364, 76);
            txtAlamat.TabIndex = 4;
            // 
            // btnSimpan
            // 
            btnSimpan.BackColor = Color.FromArgb(25, 55, 90);
            btnSimpan.Cursor = Cursors.Hand;
            btnSimpan.Enabled = false;
            btnSimpan.FlatStyle = FlatStyle.Flat;
            btnSimpan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSimpan.ForeColor = Color.White;
            btnSimpan.Location = new Point(184, 472);
            btnSimpan.Name = "btnSimpan";
            btnSimpan.Size = new Size(100, 44);
            btnSimpan.TabIndex = 5;
            btnSimpan.Text = "Simpan";
            btnSimpan.UseVisualStyleBackColor = false;
            // 
            // btnBatal
            // 
            btnBatal.Cursor = Cursors.Hand;
            btnBatal.DialogResult = DialogResult.Cancel;
            btnBatal.Location = new Point(292, 472);
            btnBatal.Name = "btnBatal";
            btnBatal.Size = new Size(100, 44);
            btnBatal.TabIndex = 6;
            btnBatal.Text = "Batal";
            // 
            // FormTambahAkunAdmin
            // 
            AcceptButton = btnSimpan;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(248, 250, 252);
            CancelButton = btnBatal;
            ClientSize = new Size(420, 544);
            Controls.Add(lblNamaLengkap);
            Controls.Add(txtNamaLengkap);
            Controls.Add(lblUsername);
            Controls.Add(txtUsername);
            Controls.Add(lblTelepon);
            Controls.Add(txtTelepon);
            Controls.Add(lblPassword);
            Controls.Add(txtPassword);
            Controls.Add(lblAlamat);
            Controls.Add(txtAlamat);
            Controls.Add(btnSimpan);
            Controls.Add(btnBatal);
            Font = new Font("Segoe UI", 10F);
            ForeColor = Color.FromArgb(35, 48, 65);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormTambahAkunAdmin";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Tambah Akun Admin";
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblNamaLengkap;
        private Label lblUsername;
        private Label lblTelepon;
        private Label lblPassword;
        private Label lblAlamat;
        internal TextBox txtNamaLengkap;
        internal TextBox txtUsername;
        internal TextBox txtTelepon;
        // TODO: Hubungkan Password dan Alamat saat penyimpanan akun dikerjakan.
        internal TextBox txtPassword;
        internal TextBox txtAlamat;
        internal Button btnSimpan;
        private Button btnBatal;
    }
}
