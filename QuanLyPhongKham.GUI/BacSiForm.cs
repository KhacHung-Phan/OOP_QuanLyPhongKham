using QuanLyPhongKham.BLL.Services;
using QuanLyPhongKham.DAL.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyPhongKham.GUI
{
    public partial class BacSiForm : Form
    {
        private readonly BacSiService _service;
        private int selectedId = -1;

        public BacSiForm()
        {
            InitializeComponent();
            _service = new BacSiService();
        }

        private void BacSiForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var danhSach = _service.GetAll().ToList();
                dgvBacSi.DataSource = danhSach;

                // Cấu hình DataGridView
                if (dgvBacSi.Columns.Count > 0)
                {
                    dgvBacSi.Columns["MaBacSi"].HeaderText = "Mã BS";
                    dgvBacSi.Columns["HoTen"].HeaderText = "Họ Tên";
                    dgvBacSi.Columns["ChuyenKhoa"].HeaderText = "Chuyên Khoa";
                    dgvBacSi.Columns["SoDienThoai"].HeaderText = "Số Điện Thoại";
                    dgvBacSi.Columns["Email"].HeaderText = "Email";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearFields()
        {
            txtHoTen.Clear();
            txtChuyenKhoa.Clear();
            txtSDT.Clear();
            txtEmail.Clear();
            selectedId = -1;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtHoTen.Text))
                {
                    MessageBox.Show("Vui lòng nhập họ tên bác sĩ.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var bs = new BacSi
                {
                    HoTen = txtHoTen.Text.Trim(),
                    ChuyenKhoa = txtChuyenKhoa.Text.Trim(),
                    SoDienThoai = txtSDT.Text.Trim(),
                    Email = txtEmail.Text.Trim()
                };

                _service.Add(bs);
                LoadData();
                ClearFields();
                MessageBox.Show("Thêm bác sĩ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvBacSi_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvBacSi.Rows.Count)
            {
                DataGridViewRow row = dgvBacSi.Rows[e.RowIndex];

                if (row.Cells["MaBacSi"].Value != null)
                {
                    selectedId = Convert.ToInt32(row.Cells["MaBacSi"].Value);
                    txtHoTen.Text = row.Cells["HoTen"].Value?.ToString() ?? "";
                    txtChuyenKhoa.Text = row.Cells["ChuyenKhoa"].Value?.ToString() ?? "";
                    txtSDT.Text = row.Cells["SoDienThoai"].Value?.ToString() ?? "";
                    txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Vui lòng chọn một bác sĩ để sửa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (string.IsNullOrWhiteSpace(txtHoTen.Text))
                {
                    MessageBox.Show("Vui lòng nhập họ tên bác sĩ.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var bs = new BacSi
                {
                    MaBacSi = selectedId,
                    HoTen = txtHoTen.Text.Trim(),
                    ChuyenKhoa = txtChuyenKhoa.Text.Trim(),
                    SoDienThoai = txtSDT.Text.Trim(),
                    Email = txtEmail.Text.Trim()
                };

                _service.Update(bs);
                LoadData();
                ClearFields();
                MessageBox.Show("Cập nhật thông tin bác sĩ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi sửa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Vui lòng chọn một bác sĩ để xóa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult dr = MessageBox.Show("Bạn có chắc chắn muốn xóa bác sĩ này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dr == DialogResult.Yes)
            {
                try
                {
                    _service.Delete(selectedId);
                    LoadData();
                    ClearFields();
                    MessageBox.Show("Xóa bác sĩ thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            ClearFields();
            LoadData();
        }
    }
}
