using System;
using System.Drawing;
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
            CauHinhGiaoDienCoGian();
        }

        private void CauHinhGiaoDienCoGian()
        {
            MinimumSize = new Size(820, 500);
            CauHinhDataGridView(dgvLichKham);
            CauHinhDataGridView(dgvPhieuKham);
            dgvLichKham.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            dgvPhieuKham.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Resize += (sender, args) => SapXepGiaoDien();
            SapXepGiaoDien();
        }

        private void CauHinhDataGridView(DataGridView grid)
        {
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = SystemColors.Window;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void SapXepGiaoDien()
        {
            int margin = 12;
            int topGridHeight = 110;
            int bottomGridHeight = 120;

            dgvLichKham.Location = new Point(margin, margin);
            dgvLichKham.Size = new Size(
                Math.Max(300, ClientSize.Width - margin * 2),
                topGridHeight);

            dgvPhieuKham.Location = new Point(
                margin,
                ClientSize.Height - bottomGridHeight - margin);
            dgvPhieuKham.Size = new Size(
                Math.Max(300, ClientSize.Width - margin * 2),
                bottomGridHeight);

            int middleTop = dgvLichKham.Bottom + 18;
            int middleBottom = dgvPhieuKham.Top - 18;
            int formTop = middleTop + Math.Max(0, (middleBottom - middleTop - 150) / 2);
            int labelWidth = 95;
            int gap = 14;
            int columnGap = 34;
            int columnWidth = Math.Max(260, (ClientSize.Width - margin * 2 - columnGap) / 2);
            int leftLabelX = margin + 20;
            int leftInputX = leftLabelX + labelWidth + gap;
            int rightLabelX = margin + columnWidth + columnGap;
            int rightInputX = rightLabelX + labelWidth + gap;
            int inputWidth = Math.Max(120, Math.Min(260, columnWidth - labelWidth - gap - 20));

            lblTrieuChung.Location = new Point(leftLabelX, formTop + 18);
            txtTrieuChung.Location = new Point(leftInputX, formTop);
            txtTrieuChung.Size = new Size(inputWidth, 50);

            label2.Location = new Point(leftLabelX, formTop + 88);
            txtChanDoan.Location = new Point(leftInputX, formTop + 70);
            txtChanDoan.Size = new Size(inputWidth, 50);

            label3.Location = new Point(rightLabelX, formTop + 18);
            txtDonThuoc.Location = new Point(rightInputX, formTop);
            txtDonThuoc.Size = new Size(inputWidth, 50);

            label4.Location = new Point(rightLabelX, formTop + 88);
            txtGhiChu.Location = new Point(rightInputX, formTop + 70);
            txtGhiChu.Size = new Size(inputWidth, 50);

            int buttonTop = formTop + 138;
            btnThem.Location = new Point(leftInputX, buttonTop);
            btnLamMoi.Location = new Point(rightInputX, buttonTop);
            btnThem.Size = new Size(150, 32);
            btnLamMoi.Size = new Size(95, 32);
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

                if (!KiemTraDuLieu(trieuChung, chanDoan, donThuoc))
                {
                    return;
                }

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
                    LoadLichKham();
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

        private bool KiemTraDuLieu(string trieuChung, string chanDoan, string donThuoc)
        {
            if (string.IsNullOrWhiteSpace(trieuChung))
            {
                MessageBox.Show("Vui lòng nhập triệu chứng.");
                txtTrieuChung.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(chanDoan))
            {
                MessageBox.Show("Vui lòng nhập chẩn đoán.");
                txtChanDoan.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(donThuoc))
            {
                MessageBox.Show("Vui lòng nhập đơn thuốc.");
                txtDonThuoc.Focus();
                return false;
            }

            return true;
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
