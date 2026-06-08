using System;
using System.Data;
using System.Windows.Forms;
using QuanLyPhongKham.DAL.Repositories;

namespace QuanLyPhongKham.GUI
{
    public partial class BenhNhanForm : Form
    {
        private readonly BenhNhanRepository benhNhanRepository = new BenhNhanRepository();

        private bool dangSua = false;

        public BenhNhanForm()
        {
            InitializeComponent();
            GanSuKien();
        }

        private void GanSuKien()
        {
            Load += BenhNhanForm_Load;

            btnThem.Click += btnThem_Click;
            btnSua.Click += btnSua_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += btnLamMoi_Click;

            dgvBenhNhan.CellClick += dgvBenhNhan_CellClick;
        }

        private void BenhNhanForm_Load(object sender, EventArgs e)
        {
            KhoiTaoComboBox();
            CauHinhDataGridView();
            LoadDanhSachBenhNhan();
            LamMoiForm();
        }

        private void KhoiTaoComboBox()
        {
            cboGioiTinh.Items.Clear();
            cboGioiTinh.Items.Add("Nam");
            cboGioiTinh.Items.Add("Nữ");
            cboGioiTinh.Items.Add("Khác");
            cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void CauHinhDataGridView()
        {
            dgvBenhNhan.AutoGenerateColumns = true;
            dgvBenhNhan.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBenhNhan.MultiSelect = false;
            dgvBenhNhan.ReadOnly = true;
            dgvBenhNhan.AllowUserToAddRows = false;
        }

        private void LoadDanhSachBenhNhan()
        {
            try
            {
                DataTable dataTable = benhNhanRepository.GetAll();
                dgvBenhNhan.DataSource = dataTable;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void KhoaNhapLieu()
        {
            txtMaBN.ReadOnly = true;
            txtTen.ReadOnly = true;
            txtDiaChi.ReadOnly = true;
            txtSoDienThoai.ReadOnly = true;

            dtpNgaySinh.Enabled = false;
            cboGioiTinh.Enabled = false;
        }

        private void MoNhapLieu()
        {
            txtMaBN.ReadOnly = true; // Mã BN luôn khóa, không cho sửa
            txtTen.ReadOnly = false;
            txtDiaChi.ReadOnly = false;
            txtSoDienThoai.ReadOnly = false;

            dtpNgaySinh.Enabled = true;
            cboGioiTinh.Enabled = true;
        }

        private bool KiemTraDuLieu()
        {
            if (string.IsNullOrWhiteSpace(txtTen.Text))
            {
                MessageBox.Show("Vui lòng nhập tên bệnh nhân.");
                txtTen.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSoDienThoai.Text))
            {
                MessageBox.Show("Vui lòng nhập số điện thoại.");
                txtSoDienThoai.Focus();
                return false;
            }

            return true;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!KiemTraDuLieu()) return;

            try
            {
                int soDong = benhNhanRepository.Add(
                    txtTen.Text.Trim(),
                    dtpNgaySinh.Value,
                    cboGioiTinh.Text,
                    txtDiaChi.Text.Trim(),
                    txtSoDienThoai.Text.Trim()
                );

                if (soDong > 0)
                {
                    MessageBox.Show("Thêm bệnh nhân thành công.");
                    LoadDanhSachBenhNhan();
                    LamMoiForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaBN.Text))
            {
                MessageBox.Show("Vui lòng chọn bệnh nhân cần sửa.");
                return;
            }

            if (!dangSua)
            {
                dangSua = true;
                MoNhapLieu();
                btnSua.Text = "Lưu sửa";
                txtTen.Focus();
                return;
            }

            if (!KiemTraDuLieu()) return;

            try
            {
                int maBN = int.Parse(txtMaBN.Text);

                int soDong = benhNhanRepository.Update(
                    maBN,
                    txtTen.Text.Trim(),
                    dtpNgaySinh.Value,
                    cboGioiTinh.Text,
                    txtDiaChi.Text.Trim(),
                    txtSoDienThoai.Text.Trim()
                );

                if (soDong > 0)
                {
                    MessageBox.Show("Sửa bệnh nhân thành công.");
                    LoadDanhSachBenhNhan();

                    dangSua = false;
                    btnSua.Text = "Sửa";
                    KhoaNhapLieu();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaBN.Text))
            {
                MessageBox.Show("Vui lòng chọn bệnh nhân cần xóa.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc muốn xóa bệnh nhân này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.No) return;

            try
            {
                int maBN = int.Parse(txtMaBN.Text);
                int soDong = benhNhanRepository.Delete(maBN);

                if (soDong > 0)
                {
                    MessageBox.Show("Xóa bệnh nhân thành công.");
                    LoadDanhSachBenhNhan();
                    LamMoiForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
        }

        private void dgvBenhNhan_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvBenhNhan.Rows[e.RowIndex];

            txtMaBN.Text = row.Cells["MaBN"].Value?.ToString();
            txtTen.Text = row.Cells["Ten"].Value?.ToString();
            cboGioiTinh.Text = row.Cells["GioiTinh"].Value?.ToString();
            txtDiaChi.Text = row.Cells["DiaChi"].Value?.ToString();
            txtSoDienThoai.Text = row.Cells["SoDienThoai"].Value?.ToString();

            object ngaySinh = row.Cells["NgaySinh"].Value;
            if (ngaySinh != null && ngaySinh != DBNull.Value)
            {
                dtpNgaySinh.Value = Convert.ToDateTime(ngaySinh);
            }
            else
            {
                dtpNgaySinh.Value = DateTime.Now;
            }

            dangSua = false;
            btnSua.Text = "Sửa";
            KhoaNhapLieu();
        }

        private void LamMoiForm()
        {
            txtMaBN.Clear();
            txtTen.Clear();
            txtDiaChi.Clear();
            txtSoDienThoai.Clear();

            cboGioiTinh.SelectedIndex = -1;
            dtpNgaySinh.Value = DateTime.Now;

            dangSua = false;
            btnSua.Text = "Sửa";

            MoNhapLieu();
            txtTen.Focus();
        }

        // Event rỗng do Designer tự sinh, giữ lại để tránh lỗi build.
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void button1_Click(object sender, EventArgs e) { }
        private void button2_Click(object sender, EventArgs e) { }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}