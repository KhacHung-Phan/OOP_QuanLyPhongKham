namespace QuanLyPhongKham.GUI
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label lblTieuDe;
        private System.Windows.Forms.Button btnBenhNhan;
        private System.Windows.Forms.Button btnBacSi;
        private System.Windows.Forms.Button btnDatLich;
        private System.Windows.Forms.Button btnPhieuKham;
        private System.Windows.Forms.Button btnTimKiem;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTieuDe = new System.Windows.Forms.Label();
            this.btnBenhNhan = new System.Windows.Forms.Button();
            this.btnBacSi = new System.Windows.Forms.Button();
            this.btnDatLich = new System.Windows.Forms.Button();
            this.btnPhieuKham = new System.Windows.Forms.Button();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblTieuDe
            this.lblTieuDe.AutoSize = true;
            this.lblTieuDe.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTieuDe.Location = new System.Drawing.Point(170, 30);
            this.lblTieuDe.Name = "lblTieuDe";
            this.lblTieuDe.Size = new System.Drawing.Size(335, 32);
            this.lblTieuDe.TabIndex = 0;
            this.lblTieuDe.Text = "QUẢN LÝ PHÒNG KHÁM";

            // btnBenhNhan
            this.btnBenhNhan.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnBenhNhan.Location = new System.Drawing.Point(210, 100);
            this.btnBenhNhan.Name = "btnBenhNhan";
            this.btnBenhNhan.Size = new System.Drawing.Size(250, 45);
            this.btnBenhNhan.TabIndex = 1;
            this.btnBenhNhan.Text = "Quản lý bệnh nhân";
            this.btnBenhNhan.UseVisualStyleBackColor = true;
            this.btnBenhNhan.Click += new System.EventHandler(this.btnBenhNhan_Click);

            // btnBacSi
            this.btnBacSi.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnBacSi.Location = new System.Drawing.Point(210, 160);
            this.btnBacSi.Name = "btnBacSi";
            this.btnBacSi.Size = new System.Drawing.Size(250, 45);
            this.btnBacSi.TabIndex = 2;
            this.btnBacSi.Text = "Quản lý bác sĩ";
            this.btnBacSi.UseVisualStyleBackColor = true;
            this.btnBacSi.Click += new System.EventHandler(this.btnBacSi_Click);

            // btnDatLich
            this.btnDatLich.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnDatLich.Location = new System.Drawing.Point(210, 220);
            this.btnDatLich.Name = "btnDatLich";
            this.btnDatLich.Size = new System.Drawing.Size(250, 45);
            this.btnDatLich.TabIndex = 3;
            this.btnDatLich.Text = "Đặt lịch khám";
            this.btnDatLich.UseVisualStyleBackColor = true;
            this.btnDatLich.Click += new System.EventHandler(this.btnDatLich_Click);

            // btnPhieuKham
            this.btnPhieuKham.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnPhieuKham.Location = new System.Drawing.Point(210, 280);
            this.btnPhieuKham.Name = "btnPhieuKham";
            this.btnPhieuKham.Size = new System.Drawing.Size(250, 45);
            this.btnPhieuKham.TabIndex = 4;
            this.btnPhieuKham.Text = "Lập phiếu khám";
            this.btnPhieuKham.UseVisualStyleBackColor = true;
            this.btnPhieuKham.Click += new System.EventHandler(this.btnPhieuKham_Click);

            // btnTimKiem
            this.btnTimKiem.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.btnTimKiem.Location = new System.Drawing.Point(210, 340);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(250, 45);
            this.btnTimKiem.TabIndex = 5;
            this.btnTimKiem.Text = "Tìm kiếm lịch khám";
            this.btnTimKiem.UseVisualStyleBackColor = true;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);

            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(680, 430);
            this.Controls.Add(this.btnTimKiem);
            this.Controls.Add(this.btnPhieuKham);
            this.Controls.Add(this.btnDatLich);
            this.Controls.Add(this.btnBacSi);
            this.Controls.Add(this.btnBenhNhan);
            this.Controls.Add(this.lblTieuDe);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MainForm";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}