namespace MyMyIwak.Views.Customer
{
    partial class ProfilCustomer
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
            tabUtama = new TabControl();
            tabProfil = new TabPage();
            lblPNama = new Label();
            txtPNama = new TextBox();
            lblPEmail = new Label();
            txtPEmail = new TextBox();
            lblPHp = new Label();
            txtPHp = new TextBox();
            lblPAlamat = new Label();
            txtPAlamat = new TextBox();
            btnSimpanProfil = new Button();
            tabPassword = new TabPage();
            lblLama = new Label();
            txtLama = new TextBox();
            lblBaru = new Label();
            txtBaru = new TextBox();
            lblKonf = new Label();
            txtKonf = new TextBox();
            chkLihat = new CheckBox();
            lblSyarat = new Label();
            btnGanti = new Button();
            tabUtama.SuspendLayout();
            tabProfil.SuspendLayout();
            tabPassword.SuspendLayout();
            SuspendLayout();
            // 
            // tabUtama
            // 
            tabUtama.Controls.Add(tabProfil);
            tabUtama.Controls.Add(tabPassword);
            tabUtama.Dock = DockStyle.Fill;
            tabUtama.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tabUtama.Location = new Point(0, 0);
            tabUtama.Name = "tabUtama";
            tabUtama.SelectedIndex = 0;
            tabUtama.Size = new Size(520, 470);
            tabUtama.TabIndex = 0;
            // 
            // tabProfil
            // 
            tabProfil.BackColor = Color.White;
            tabProfil.Controls.Add(lblPNama);
            tabProfil.Controls.Add(txtPNama);
            tabProfil.Controls.Add(lblPEmail);
            tabProfil.Controls.Add(txtPEmail);
            tabProfil.Controls.Add(lblPHp);
            tabProfil.Controls.Add(txtPHp);
            tabProfil.Controls.Add(lblPAlamat);
            tabProfil.Controls.Add(txtPAlamat);
            tabProfil.Controls.Add(btnSimpanProfil);
            tabProfil.Location = new Point(4, 30);
            tabProfil.Name = "tabProfil";
            tabProfil.Size = new Size(512, 436);
            tabProfil.TabIndex = 0;
            tabProfil.Text = "Ubah Profil";
            // 
            // lblPNama
            // 
            lblPNama.AutoSize = true;
            lblPNama.Location = new Point(30, 25);
            lblPNama.Name = "lblPNama";
            lblPNama.Size = new Size(100, 19);
            lblPNama.TabIndex = 0;
            lblPNama.Text = "Nama Lengkap";
            // 
            // txtPNama
            // 
            txtPNama.Location = new Point(30, 48);
            txtPNama.Name = "txtPNama";
            txtPNama.Size = new Size(450, 25);
            txtPNama.TabIndex = 1;
            // 
            // lblPEmail
            // 
            lblPEmail.AutoSize = true;
            lblPEmail.Location = new Point(30, 90);
            lblPEmail.Name = "lblPEmail";
            lblPEmail.Size = new Size(41, 19);
            lblPEmail.TabIndex = 2;
            lblPEmail.Text = "Email";
            // 
            // txtPEmail
            // 
            txtPEmail.Location = new Point(30, 113);
            txtPEmail.Name = "txtPEmail";
            txtPEmail.Size = new Size(450, 25);
            txtPEmail.TabIndex = 3;
            // 
            // lblPHp
            // 
            lblPHp.AutoSize = true;
            lblPHp.Location = new Point(30, 155);
            lblPHp.Name = "lblPHp";
            lblPHp.Size = new Size(55, 19);
            lblPHp.TabIndex = 4;
            lblPHp.Text = "No. HP";
            // 
            // txtPHp
            // 
            txtPHp.Location = new Point(30, 178);
            txtPHp.MaxLength = 15;
            txtPHp.Name = "txtPHp";
            txtPHp.Size = new Size(450, 25);
            txtPHp.TabIndex = 5;
            // 
            // lblPAlamat
            // 
            lblPAlamat.AutoSize = true;
            lblPAlamat.Location = new Point(30, 220);
            lblPAlamat.Name = "lblPAlamat";
            lblPAlamat.Size = new Size(50, 19);
            lblPAlamat.TabIndex = 6;
            lblPAlamat.Text = "Alamat";
            // 
            // txtPAlamat
            // 
            txtPAlamat.Location = new Point(30, 243);
            txtPAlamat.Multiline = true;
            txtPAlamat.Name = "txtPAlamat";
            txtPAlamat.ScrollBars = ScrollBars.Vertical;
            txtPAlamat.Size = new Size(450, 80);
            txtPAlamat.TabIndex = 7;
            // 
            // btnSimpanProfil
            // 
            btnSimpanProfil.BackColor = Color.FromArgb(196, 66, 12);
            btnSimpanProfil.Cursor = Cursors.Hand;
            btnSimpanProfil.FlatAppearance.BorderSize = 0;
            btnSimpanProfil.FlatStyle = FlatStyle.Flat;
            btnSimpanProfil.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSimpanProfil.ForeColor = Color.White;
            btnSimpanProfil.Location = new Point(30, 350);
            btnSimpanProfil.Name = "btnSimpanProfil";
            btnSimpanProfil.Size = new Size(450, 45);
            btnSimpanProfil.TabIndex = 8;
            btnSimpanProfil.Text = "Simpan Perubahan";
            btnSimpanProfil.UseVisualStyleBackColor = false;
            btnSimpanProfil.Click += btnSimpanProfil_Click;
            // 
            // tabPassword
            // 
            tabPassword.BackColor = Color.White;
            tabPassword.Controls.Add(lblLama);
            tabPassword.Controls.Add(txtLama);
            tabPassword.Controls.Add(lblBaru);
            tabPassword.Controls.Add(txtBaru);
            tabPassword.Controls.Add(lblKonf);
            tabPassword.Controls.Add(txtKonf);
            tabPassword.Controls.Add(chkLihat);
            tabPassword.Controls.Add(lblSyarat);
            tabPassword.Controls.Add(btnGanti);
            tabPassword.Location = new Point(4, 30);
            tabPassword.Name = "tabPassword";
            tabPassword.Size = new Size(512, 436);
            tabPassword.TabIndex = 1;
            tabPassword.Text = "Ganti Password";
            // 
            // lblLama
            // 
            lblLama.AutoSize = true;
            lblLama.Location = new Point(30, 25);
            lblLama.Name = "lblLama";
            lblLama.Size = new Size(100, 19);
            lblLama.TabIndex = 0;
            lblLama.Text = "Password Lama";
            // 
            // txtLama
            // 
            txtLama.Location = new Point(30, 48);
            txtLama.Name = "txtLama";
            txtLama.Size = new Size(450, 25);
            txtLama.TabIndex = 1;
            txtLama.UseSystemPasswordChar = true;
            // 
            // lblBaru
            // 
            lblBaru.AutoSize = true;
            lblBaru.Location = new Point(30, 90);
            lblBaru.Name = "lblBaru";
            lblBaru.Size = new Size(100, 19);
            lblBaru.TabIndex = 2;
            lblBaru.Text = "Password Baru";
            // 
            // txtBaru
            // 
            txtBaru.Location = new Point(30, 113);
            txtBaru.Name = "txtBaru";
            txtBaru.Size = new Size(450, 25);
            txtBaru.TabIndex = 3;
            txtBaru.UseSystemPasswordChar = true;
            // 
            // lblKonf
            // 
            lblKonf.AutoSize = true;
            lblKonf.Location = new Point(30, 155);
            lblKonf.Name = "lblKonf";
            lblKonf.Size = new Size(160, 19);
            lblKonf.TabIndex = 4;
            lblKonf.Text = "Konfirmasi Password Baru";
            // 
            // txtKonf
            // 
            txtKonf.Location = new Point(30, 178);
            txtKonf.Name = "txtKonf";
            txtKonf.Size = new Size(450, 25);
            txtKonf.TabIndex = 5;
            txtKonf.UseSystemPasswordChar = true;
            // 
            // chkLihat
            // 
            chkLihat.AutoSize = true;
            chkLihat.Location = new Point(30, 220);
            chkLihat.Name = "chkLihat";
            chkLihat.Size = new Size(150, 23);
            chkLihat.TabIndex = 6;
            chkLihat.Text = "Tampilkan password";
            chkLihat.UseVisualStyleBackColor = true;
            chkLihat.CheckedChanged += chkLihat_CheckedChanged;
            // 
            // lblSyarat
            // 
            lblSyarat.ForeColor = Color.FromArgb(100, 100, 100);
            lblSyarat.Location = new Point(30, 255);
            lblSyarat.Name = "lblSyarat";
            lblSyarat.Size = new Size(450, 40);
            lblSyarat.TabIndex = 7;
            lblSyarat.Text = "Password baru minimal 6 karakter dan harus berbeda dari password lama.";
            // 
            // btnGanti
            // 
            btnGanti.BackColor = Color.FromArgb(196, 66, 12);
            btnGanti.Cursor = Cursors.Hand;
            btnGanti.FlatAppearance.BorderSize = 0;
            btnGanti.FlatStyle = FlatStyle.Flat;
            btnGanti.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnGanti.ForeColor = Color.White;
            btnGanti.Location = new Point(30, 320);
            btnGanti.Name = "btnGanti";
            btnGanti.Size = new Size(450, 45);
            btnGanti.TabIndex = 8;
            btnGanti.Text = "Ganti Password";
            btnGanti.UseVisualStyleBackColor = false;
            btnGanti.Click += btnGanti_Click;
            // 
            // ProfilCustomer
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(520, 470);
            Controls.Add(tabUtama);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ProfilCustomer";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Profil Saya";
            tabUtama.ResumeLayout(false);
            tabProfil.ResumeLayout(false);
            tabProfil.PerformLayout();
            tabPassword.ResumeLayout(false);
            tabPassword.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabUtama;
        private TabPage tabProfil;
        private TabPage tabPassword;
        private Label lblPNama;
        private TextBox txtPNama;
        private Label lblPEmail;
        private TextBox txtPEmail;
        private Label lblPHp;
        private TextBox txtPHp;
        private Label lblPAlamat;
        private TextBox txtPAlamat;
        private Button btnSimpanProfil;
        private Label lblLama;
        private TextBox txtLama;
        private Label lblBaru;
        private TextBox txtBaru;
        private Label lblKonf;
        private TextBox txtKonf;
        private CheckBox chkLihat;
        private Label lblSyarat;
        private Button btnGanti;
    }
}