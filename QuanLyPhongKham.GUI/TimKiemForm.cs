using System;
using System.Data;
using System.Windows.Forms;
using QuanLyPhongKham.BLL.Services;

namespace QuanLyPhongKham.GUI
{
    public partial class TimKiemForm : Form
    {
        private readonly LichKhamService lichKhamService;

        public TimKiemForm()
        {
            InitializeComponent();
            lichKhamService = new LichKhamService();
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