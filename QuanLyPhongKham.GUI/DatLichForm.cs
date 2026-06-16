using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyPhongKham.DAL.Repositories;

namespace QuanLyPhongKham.GUI
{
    public partial class DatLichForm : Form
    {
        private readonly LichKhamRepository lichKhamRepository = new LichKhamRepository();

        public DatLichForm()
        {
            InitializeComponent();
            CauHinhGiaoDienCoGian();
        }

        private void DatLichForm_Load(object sender, EventArgs e)
        {
            LoadBenhNhan();
            LoadBacSi();
            LoadLichKham();

            txtTrangThai.Text = "Chờ khám";

            dtpNgayGioKham.Format = DateTimePickerFormat.Custom;
            dtpNgayGioKham.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpNgayGioKham.ShowUpDown = true;
            dtpNgayGioKham.MinDate = DateTime.Today;
            dtpNgayGioKham.Value = LayThoiDiemMacDinh();
        }

        private void LoadBenhNhan()
        {
            DataTable dt = lichKhamRepository.GetAllBenhNhan();

            cboBenhNhan.DataSource = dt;
            cboBenhNhan.DisplayMember = "Ten";
            cboBenhNhan.ValueMember = "MaBN";
            cboBenhNhan.SelectedIndex = -1;
        }

        private void LoadBacSi()
        {
            DataTable dt = lichKhamRepository.GetAllBacSi();

            cboBacSi.DataSource = dt;
            cboBacSi.DisplayMember = "Ten";
            cboBacSi.ValueMember = "MaBS";
            cboBacSi.SelectedIndex = -1;
        }

        private void LoadLichKham()
        {
            dgvLichKham.DataSource = lichKhamRepository.GetAllLichKham();

            dgvLichKham.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvLichKham.ReadOnly = true;
            dgvLichKham.AllowUserToAddRows = false;
            dgvLichKham.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void btnDatLich_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboBenhNhan.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn bệnh nhân.");
                    return;
                }

                if (cboBacSi.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn bác sĩ.");
                    return;
                }

                int maBN = Convert.ToInt32(cboBenhNhan.SelectedValue);
                int maBS = Convert.ToInt32(cboBacSi.SelectedValue);

                DateTime thoiDiemKham = LayThoiDiemKhamDaChon();

                if (thoiDiemKham < DateTime.Now)
                {
                    MessageBox.Show("Không được đặt lịch khám ở thời gian đã qua. Vui lòng chọn thời gian từ hiện tại trở đi.");
                    dtpNgayGioKham.Value = LayThoiDiemMacDinh();
                    dtpNgayGioKham.Focus();
                    return;
                }

                DateTime ngayKham = thoiDiemKham.Date;
                TimeSpan gioKham = thoiDiemKham.TimeOfDay;

                string trangThai = txtTrangThai.Text.Trim();

                if (string.IsNullOrWhiteSpace(trangThai))
                {
                    trangThai = "Chờ khám";
                }

                bool biTrung = lichKhamRepository.IsTrungLich(maBS, ngayKham, gioKham);

                if (biTrung)
                {
                    MessageBox.Show("Không thể đặt 2 bệnh nhân cùng một bác sĩ trong cùng mốc thời gian. Vui lòng chọn thời gian khác.");
                    return;
                }

                int result = lichKhamRepository.AddLichKham(maBN, maBS, ngayKham, gioKham, trangThai);

                if (result > 0)
                {
                    MessageBox.Show("Đặt lịch khám thành công.");
                    LoadLichKham();
                    LamMoiForm();
                }
                else
                {
                    MessageBox.Show("Đặt lịch khám thất bại.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đặt lịch khám: " + ex.Message);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void LamMoiForm()
        {
            cboBenhNhan.SelectedIndex = -1;
            cboBacSi.SelectedIndex = -1;
            dtpNgayGioKham.Value = LayThoiDiemMacDinh();
            txtTrangThai.Text = "Chờ khám";
        }

        private DateTime LayThoiDiemKhamDaChon()
        {
            DateTime value = dtpNgayGioKham.Value;
            return new DateTime(value.Year, value.Month, value.Day, value.Hour, value.Minute, 0);
        }

        private DateTime LayThoiDiemMacDinh()
        {
            DateTime now = DateTime.Now;
            DateTime rounded = new DateTime(now.Year, now.Month, now.Day, now.Hour, now.Minute, 0);

            if (now.Second > 0 || now.Millisecond > 0)
            {
                rounded = rounded.AddMinutes(1);
            }

            return rounded;
        }

        private void CauHinhGiaoDienCoGian()
        {
            MinimumSize = new Size(820, 500);
            dgvLichKham.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Resize += (sender, args) => SapXepGiaoDien();
            SapXepGiaoDien();
        }

        private void SapXepGiaoDien()
        {
            int margin = 24;
            int labelX = 44;
            int controlX = 190;
            int controlWidth = Math.Min(340, Math.Max(220, ClientSize.Width - controlX - margin));
            int rowHeight = 36;
            int top = 50;

            label1.Location = new Point(margin, 16);

            label2.Location = new Point(labelX, top + 6);
            cboBenhNhan.Location = new Point(controlX, top);
            cboBenhNhan.Size = new Size(controlWidth, cboBenhNhan.Height);

            label3.Location = new Point(labelX, top + rowHeight + 6);
            cboBacSi.Location = new Point(controlX, top + rowHeight);
            cboBacSi.Size = new Size(controlWidth, cboBacSi.Height);

            label4.Location = new Point(labelX, top + rowHeight * 2 + 6);
            dtpNgayGioKham.Location = new Point(controlX, top + rowHeight * 2);
            dtpNgayGioKham.Size = new Size(Math.Min(240, controlWidth), dtpNgayGioKham.Height);

            label5.Location = new Point(labelX, top + rowHeight * 3 + 6);
            txtTrangThai.Location = new Point(controlX, top + rowHeight * 3);
            txtTrangThai.Size = new Size(Math.Min(220, controlWidth), txtTrangThai.Height);

            int buttonTop = top + rowHeight * 4 + 18;
            btnDatLich.Location = new Point(controlX, buttonTop);
            btnDatLich.Size = new Size(100, 30);
            btnLamMoi.Location = new Point(controlX + 116, buttonTop);
            btnLamMoi.Size = new Size(100, 30);

            int gridTop = buttonTop + 68;
            label6.Location = new Point(margin, gridTop - 28);
            dgvLichKham.Location = new Point(margin, gridTop);
            dgvLichKham.Size = new Size(
                Math.Max(260, ClientSize.Width - margin * 2),
                Math.Max(120, ClientSize.Height - gridTop - margin));
        }

        private void label1_Click(object sender, EventArgs e)
        {
            // Không cần xử lý gì ở đây
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Không cần xử lý gì
        }

        private void label3_Click(object sender, EventArgs e)
        {
            // Không cần xử lý gì
        }

    }
}
