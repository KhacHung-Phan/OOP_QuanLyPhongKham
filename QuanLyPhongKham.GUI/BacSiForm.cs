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
            CauHinhGiaoDienCoGian();
        }

        private void CauHinhGiaoDienCoGian()
        {
            MinimumSize = new Size(720, 560);
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            dgvBacSi.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            txtHoTen.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtChuyenKhoa.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSDT.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtEmail.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;

            CauHinhDataGridView();
            Resize += (sender, args) => SapXepGiaoDien();
            SapXepGiaoDien();
        }

        private void CauHinhDataGridView()
        {
            dgvBacSi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBacSi.BackgroundColor = SystemColors.Window;
            dgvBacSi.ReadOnly = true;
            dgvBacSi.AllowUserToAddRows = false;
            dgvBacSi.AllowUserToDeleteRows = false;
            dgvBacSi.AllowUserToResizeRows = false;
            dgvBacSi.MultiSelect = false;
            dgvBacSi.RowHeadersWidth = 36;
            dgvBacSi.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void SapXepGiaoDien()
        {
            int margin = 12;
            int commandWidth = 150;
            int topGroupHeight = 200;

            groupBox2.Location = new Point(ClientSize.Width - margin - commandWidth, margin);
            groupBox2.Size = new Size(commandWidth, topGroupHeight);

            groupBox1.Location = new Point(margin, margin);
            groupBox1.Size = new Size(
                Math.Max(420, groupBox2.Left - margin * 2),
                topGroupHeight);

            int textWidth = Math.Max(180, groupBox1.ClientSize.Width - 150);
            txtHoTen.Size = new Size(textWidth, txtHoTen.Height);
            txtChuyenKhoa.Size = new Size(textWidth, txtChuyenKhoa.Height);
            txtSDT.Size = new Size(textWidth, txtSDT.Height);
            txtEmail.Size = new Size(textWidth, txtEmail.Height);

            int gridTop = groupBox1.Bottom + 8;
            dgvBacSi.Location = new Point(margin, gridTop);
            dgvBacSi.Size = new Size(
                Math.Max(400, ClientSize.Width - margin * 2),
                Math.Max(200, ClientSize.Height - gridTop - margin));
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
                    dgvBacSi.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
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

        private bool KiemTraDuLieu()
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Vui lòng nhập họ tên bác sĩ.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtChuyenKhoa.Text))
            {
                MessageBox.Show("Vui lòng nhập chuyên khoa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtChuyenKhoa.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSDT.Text))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSDT.Focus();
                return false;
            }

            return true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                if (!KiemTraDuLieu()) return;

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
                if (!KiemTraDuLieu()) return;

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
