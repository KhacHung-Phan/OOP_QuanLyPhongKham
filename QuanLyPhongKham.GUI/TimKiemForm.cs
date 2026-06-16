using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using QuanLyPhongKham.BLL;

namespace QuanLyPhongKham.GUI
{
    public partial class TimKiemForm : Form
    {
        private readonly LichKhamService lichKhamService;

        public TimKiemForm()
        {
            InitializeComponent();
            lichKhamService = new LichKhamService();
            CauHinhGiaoDienCoGian();
        }

        private void CauHinhGiaoDienCoGian()
        {
            MinimumSize = new Size(850, 500);
            dgvLichKham.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Resize += (sender, args) => SapXepGiaoDien();
            SapXepGiaoDien();
        }

        private void SapXepGiaoDien()
        {
            int margin = 30;
            int contentWidth = Math.Min(770, Math.Max(720, ClientSize.Width - margin * 2));
            int left = Math.Max(margin, (ClientSize.Width - contentWidth) / 2);

            lblTieuDe.Location = new Point(
                Math.Max(margin, (ClientSize.Width - lblTieuDe.Width) / 2),
                20);

            lblTuKhoa.Location = new Point(left, 80);
            txtTuKhoa.Location = new Point(left + 80, 76);
            txtTuKhoa.Size = new Size(220, txtTuKhoa.Height);

            lblTuNgay.Location = new Point(left + 330, 80);
            dtpTuNgay.Location = new Point(left + 400, 76);

            lblDenNgay.Location = new Point(left + 560, 80);
            dtpDenNgay.Location = new Point(left + 630, 76);

            lblTrangThai.Location = new Point(left, 125);
            cboTrangThai.Location = new Point(left + 80, 121);
            cboTrangThai.Size = new Size(220, cboTrangThai.Height);

            btnTimKiem.Location = new Point(left + 400, 118);
            btnLamMoi.Location = new Point(left + 540, 118);

            dgvLichKham.Location = new Point(margin, 170);
            dgvLichKham.Size = new Size(
                Math.Max(300, ClientSize.Width - margin * 2),
                Math.Max(200, ClientSize.Height - 200));
        }

        private void TimKiemForm_Load(object sender, EventArgs e)
        {
            KhoiTaoTrangThai();
            TaiDanhSachLichKham();
        }

        private void KhoiTaoTrangThai()
        {
            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("Tất cả");
            cboTrangThai.Items.Add("Chờ khám");
            cboTrangThai.Items.Add("Đã đặt lịch");
            cboTrangThai.Items.Add("Đã khám");
            cboTrangThai.Items.Add("Đã hủy");
            cboTrangThai.SelectedIndex = 0;

            dtpTuNgay.Checked = false;
            dtpDenNgay.Checked = false;
        }

        private void TaiDanhSachLichKham()
        {
            try
            {
                DataTable dataTable = lichKhamService.LayTatCaLichKham();
                dgvLichKham.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể tải danh sách lịch khám.\nLỗi: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            try
            {
                string tuKhoa = txtTuKhoa.Text.Trim();

                DateTime? tuNgay = dtpTuNgay.Checked
                    ? dtpTuNgay.Value.Date
                    : (DateTime?)null;

                DateTime? denNgay = dtpDenNgay.Checked
                    ? dtpDenNgay.Value.Date
                    : (DateTime?)null;

                string trangThai = cboTrangThai.SelectedItem?.ToString();

                if (trangThai == "Tất cả")
                {
                    trangThai = string.Empty;
                }

                DataTable dataTable = lichKhamService.TimKiemLichKham(
                    tuKhoa,
                    tuNgay,
                    denNgay,
                    trangThai
                );

                dgvLichKham.DataSource = dataTable;

                if (dataTable.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Không tìm thấy lịch khám phù hợp.",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Tìm kiếm lịch khám thất bại.\nLỗi: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtTuKhoa.Clear();
            cboTrangThai.SelectedIndex = 0;
            dtpTuNgay.Checked = false;
            dtpDenNgay.Checked = false;

            TaiDanhSachLichKham();
        }
    }
}
