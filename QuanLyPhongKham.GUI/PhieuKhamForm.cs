using System;
using System.Windows.Forms;
using QuanLyPhongKham.BLL;

namespace QuanLyPhongKham.GUI
{
    public partial class PhieuKhamForm : Form
    {
        private readonly PhieuKhamService phieuKhamService;
        private int maLKDangChon = 0;

        public PhieuKhamForm()
        {
            InitializeComponent();
            phieuKhamService = new PhieuKhamService();
        }

        private void PhieuKhamForm_Load(object sender, EventArgs e)
        {
            LoadLichKham();
            LoadPhieuKham();
        }

        private void LoadLichKham()
        {
            try
            {
                dgvLichKham.DataSource = phieuKhamService.GetAllLichKham();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải lịch khám: " + ex.Message);
            }
        }

        private void LoadPhieuKham()
        {
            try
            {
                dgvPhieuKham.DataSource = phieuKhamService.GetAllPhieuKham();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải phiếu khám: " + ex.Message);
            }
        }

        private void dgvLichKham_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dgvLichKham.Rows[e.RowIndex];
                    maLKDangChon = Convert.ToInt32(row.Cells["MaLK"].Value);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi chọn lịch khám: " + ex.Message);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                string trieuChung = txtTrieuChung.Text.Trim();
                string chanDoan = txtChanDoan.Text.Trim();
                string donThuoc = txtDonThuoc.Text.Trim();
                string ghiChu = txtGhiChu.Text.Trim();

                bool ketQua = phieuKhamService.AddPhieuKham(
                    maLKDangChon,
                    trieuChung,
                    chanDoan,
                    donThuoc,
                    ghiChu
                );

                if (ketQua)
                {
                    MessageBox.Show("Thêm phiếu khám thành công.");
                    ClearInput();
                    LoadPhieuKham();
                }
                else
                {
                    MessageBox.Show("Thêm phiếu khám thất bại.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm phiếu khám: " + ex.Message);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            try
            {
                ClearInput();
                LoadLichKham();
                LoadPhieuKham();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi làm mới dữ liệu: " + ex.Message);
            }
        }

        private void ClearInput()
        {
            maLKDangChon = 0;
            txtTrieuChung.Clear();
            txtChanDoan.Clear();
            txtDonThuoc.Clear();
            txtGhiChu.Clear();
        }

        private void txtDonThuoc_TextChanged(object sender, EventArgs e)
        {

        }
    }
}