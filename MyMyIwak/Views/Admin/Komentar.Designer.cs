namespace MyMyIwak.Views.Admin
{
    partial class Komentar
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Komentar));
            DataGridViewCellStyle headerStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle rowStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle altRowStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle noStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle hapusStyle = new DataGridViewCellStyle();
            DataGridViewCellStyle balasStyle = new DataGridViewCellStyle();
            sidebarAdmin1 = new SidebarAdmin();
            komentar1 = new Panel();
            label1 = new Label();
            label2 = new Label();
            pnlTabel = new Panel();
            pnlHeader = new Panel();
            lblJudul = new Label();
            dgvKomentar = new DataGridView();
            colNo = new DataGridViewTextBoxColumn();
            colNama = new DataGridViewTextBoxColumn();
            colKomentar = new DataGridViewTextBoxColumn();
            colHapus = new DataGridViewButtonColumn();
            colBalas = new DataGridViewButtonColumn();
            komentar1.SuspendLayout();
            pnlTabel.SuspendLayout();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKomentar).BeginInit();
            SuspendLayout();
            // 
            // sidebarAdmin1
            // 
            sidebarAdmin1.Location = new Point(0, 0);
            sidebarAdmin1.Name = "sidebarAdmin1";
            sidebarAdmin1.Size = new Size(497, 1080);
            sidebarAdmin1.TabIndex = 0;
            // 
            // komentar1
            // 
            komentar1.BackColor = Color.Transparent;
            komentar1.Controls.Add(label2);
            komentar1.Controls.Add(label1);
            komentar1.Location = new Point(567, 164);
            komentar1.Name = "komentar1";
            komentar1.Size = new Size(407, 152);
            komentar1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(15, 10);
            label1.Name = "label1";
            label1.Size = new Size(190, 30);
            label1.TabIndex = 0;
            label1.Text = "TOTAL KOMENTAR";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 36F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(15, 52);
            label2.Name = "label2";
            label2.Size = new Size(55, 65);
            label2.TabIndex = 2;
            label2.Text = "0";
            // 
            // pnlTabel
            // 
            pnlTabel.BackColor = Color.White;
            pnlTabel.Controls.Add(dgvKomentar);
            pnlTabel.Controls.Add(pnlHeader);
            pnlTabel.Location = new Point(567, 360);
            pnlTabel.Name = "pnlTabel";
            pnlTabel.Size = new Size(1250, 480);
            pnlTabel.TabIndex = 2;
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(9, 85, 171);
            pnlHeader.Controls.Add(lblJudul);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1250, 40);
            pnlHeader.TabIndex = 1;
            // 
            // lblJudul
            // 
            lblJudul.AutoSize = true;
            lblJudul.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblJudul.ForeColor = Color.White;
            lblJudul.Location = new Point(14, 11);
            lblJudul.Name = "lblJudul";
            lblJudul.Size = new Size(70, 19);
            lblJudul.TabIndex = 0;
            lblJudul.Text = "Komentar";
            // 
            // dgvKomentar
            // 
            dgvKomentar.AllowUserToAddRows = false;
            dgvKomentar.AllowUserToDeleteRows = false;
            dgvKomentar.AllowUserToResizeRows = false;
            dgvKomentar.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKomentar.BackgroundColor = Color.White;
            dgvKomentar.BorderStyle = BorderStyle.None;
            dgvKomentar.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvKomentar.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            headerStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headerStyle.BackColor = Color.White;
            headerStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            headerStyle.ForeColor = Color.Black;
            headerStyle.SelectionBackColor = Color.White;
            headerStyle.SelectionForeColor = Color.Black;
            dgvKomentar.ColumnHeadersDefaultCellStyle = headerStyle;
            dgvKomentar.ColumnHeadersHeight = 42;
            dgvKomentar.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvKomentar.Columns.AddRange(new DataGridViewColumn[] { colNo, colNama, colKomentar, colHapus, colBalas });
            rowStyle.BackColor = Color.White;
            rowStyle.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rowStyle.ForeColor = Color.Black;
            rowStyle.SelectionBackColor = Color.FromArgb(225, 236, 248);
            rowStyle.SelectionForeColor = Color.Black;
            dgvKomentar.DefaultCellStyle = rowStyle;
            altRowStyle.BackColor = Color.FromArgb(243, 243, 243);
            dgvKomentar.AlternatingRowsDefaultCellStyle = altRowStyle;
            dgvKomentar.Dock = DockStyle.Fill;
            dgvKomentar.EnableHeadersVisualStyles = false;
            dgvKomentar.GridColor = Color.FromArgb(220, 226, 232);
            dgvKomentar.Location = new Point(0, 40);
            dgvKomentar.MultiSelect = false;
            dgvKomentar.Name = "dgvKomentar";
            dgvKomentar.ReadOnly = true;
            dgvKomentar.RowHeadersVisible = false;
            dgvKomentar.RowTemplate.Height = 40;
            dgvKomentar.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvKomentar.Size = new Size(1250, 440);
            dgvKomentar.TabIndex = 0;
            dgvKomentar.CellContentClick += dgvKomentar_CellContentClick;
            // 
            // colNo
            // 
            noStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colNo.DefaultCellStyle = noStyle;
            colNo.FillWeight = 7F;
            colNo.HeaderText = "No.";
            colNo.Name = "colNo";
            colNo.ReadOnly = true;
            // 
            // colNama
            // 
            colNama.FillWeight = 17F;
            colNama.HeaderText = "Nama";
            colNama.Name = "colNama";
            colNama.ReadOnly = true;
            // 
            // colKomentar
            // 
            colKomentar.FillWeight = 46F;
            colKomentar.HeaderText = "Komentar";
            colKomentar.Name = "colKomentar";
            colKomentar.ReadOnly = true;
            // 
            // colHapus
            // 
            hapusStyle.BackColor = Color.White;
            hapusStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            hapusStyle.ForeColor = Color.Red;
            hapusStyle.SelectionBackColor = Color.White;
            hapusStyle.SelectionForeColor = Color.Red;
            colHapus.DefaultCellStyle = hapusStyle;
            colHapus.FillWeight = 15F;
            colHapus.FlatStyle = FlatStyle.Flat;
            colHapus.HeaderText = "Aksi";
            colHapus.Name = "colHapus";
            colHapus.ReadOnly = true;
            colHapus.Text = "Hapus";
            colHapus.UseColumnTextForButtonValue = true;
            // 
            // colBalas
            // 
            balasStyle.BackColor = Color.White;
            balasStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            balasStyle.ForeColor = Color.FromArgb(0, 150, 110);
            balasStyle.SelectionBackColor = Color.White;
            balasStyle.SelectionForeColor = Color.FromArgb(0, 150, 110);
            colBalas.DefaultCellStyle = balasStyle;
            colBalas.FillWeight = 15F;
            colBalas.FlatStyle = FlatStyle.Flat;
            colBalas.HeaderText = "";
            colBalas.Name = "colBalas";
            colBalas.ReadOnly = true;
            colBalas.Text = "Balas";
            colBalas.UseColumnTextForButtonValue = true;
            // 
            // Komentar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(1904, 1041);
            Controls.Add(pnlTabel);
            Controls.Add(komentar1);
            Controls.Add(sidebarAdmin1);
            Name = "Komentar";
            Text = "Komentar";
            komentar1.ResumeLayout(false);
            komentar1.PerformLayout();
            pnlTabel.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKomentar).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private SidebarAdmin sidebarAdmin1;
        private Panel komentar1;
        private Label label1;
        private Label label2;
        private Panel pnlTabel;
        private Panel pnlHeader;
        private Label lblJudul;
        private DataGridView dgvKomentar;
        private DataGridViewTextBoxColumn colNo;
        private DataGridViewTextBoxColumn colNama;
        private DataGridViewTextBoxColumn colKomentar;
        private DataGridViewButtonColumn colHapus;
        private DataGridViewButtonColumn colBalas;
    }
}