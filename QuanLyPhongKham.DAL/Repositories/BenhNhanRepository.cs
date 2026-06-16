using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyPhongKham.DAL.Repositories
{
    public class BenhNhanRepository
    {
        public DataTable GetAll()
        {
            try
            {
                string query = @"
                    SELECT MaBN, Ten, NgaySinh, GioiTinh, DiaChi, SoDienThoai
                    FROM BenhNhan";

                return DatabaseHelper.ExecuteQuery(query);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi lấy danh sách bệnh nhân: " + ex.Message, ex);
            }
        }

        public int Add(string ten, DateTime? ngaySinh, string gioiTinh, string diaChi, string soDienThoai)
        {
            try
            {
                KiemTraNgaySinh(ngaySinh);

                string query = @"
                    INSERT INTO BenhNhan (Ten, NgaySinh, GioiTinh, DiaChi, SoDienThoai)
                    VALUES (@Ten, @NgaySinh, @GioiTinh, @DiaChi, @SoDienThoai)";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@Ten", ten),
                    new SqlParameter("@NgaySinh", ngaySinh.HasValue ? (object)ngaySinh.Value.Date : DBNull.Value),
                    new SqlParameter("@GioiTinh", string.IsNullOrWhiteSpace(gioiTinh) ? (object)DBNull.Value : gioiTinh),
                    new SqlParameter("@DiaChi", string.IsNullOrWhiteSpace(diaChi) ? (object)DBNull.Value : diaChi),
                    new SqlParameter("@SoDienThoai", soDienThoai)
                };

                return DatabaseHelper.ExecuteNonQuery(query, parameters);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi thêm bệnh nhân: " + ex.Message, ex);
            }
        }

        public int Update(int maBN, string ten, DateTime? ngaySinh, string gioiTinh, string diaChi, string soDienThoai)
        {
            try
            {
                KiemTraNgaySinh(ngaySinh);

                string query = @"
                    UPDATE BenhNhan
                    SET Ten = @Ten,
                        NgaySinh = @NgaySinh,
                        GioiTinh = @GioiTinh,
                        DiaChi = @DiaChi,
                        SoDienThoai = @SoDienThoai
                    WHERE MaBN = @MaBN";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@MaBN", maBN),
                    new SqlParameter("@Ten", ten),
                    new SqlParameter("@NgaySinh", ngaySinh.HasValue ? (object)ngaySinh.Value.Date : DBNull.Value),
                    new SqlParameter("@GioiTinh", string.IsNullOrWhiteSpace(gioiTinh) ? (object)DBNull.Value : gioiTinh),
                    new SqlParameter("@DiaChi", string.IsNullOrWhiteSpace(diaChi) ? (object)DBNull.Value : diaChi),
                    new SqlParameter("@SoDienThoai", soDienThoai)
                };

                return DatabaseHelper.ExecuteNonQuery(query, parameters);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi sửa bệnh nhân: " + ex.Message, ex);
            }
        }

        private void KiemTraNgaySinh(DateTime? ngaySinh)
        {
            if (ngaySinh.HasValue && ngaySinh.Value.Date > DateTime.Today)
            {
                throw new ArgumentException("Ngày sinh phải nhỏ hơn hoặc bằng thời điểm hiện tại.");
            }
        }

        public int Delete(int maBN)
        {
            if (DaCoLichKham(maBN))
            {
                throw new InvalidOperationException("Không thể xóa bệnh nhân này vì đã có lịch khám. Vui lòng xóa lịch khám liên quan trước hoặc giữ lại hồ sơ bệnh nhân.");
            }

            try
            {
                string query = @"
                    DELETE FROM BenhNhan
                    WHERE MaBN = @MaBN";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@MaBN", maBN)
                };

                return DatabaseHelper.ExecuteNonQuery(query, parameters);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi xóa bệnh nhân: " + ex.Message, ex);
            }
        }

        private bool DaCoLichKham(int maBN)
        {
            string query = @"
                SELECT COUNT(*) AS SoLuong
                FROM LichKham
                WHERE MaBN = @MaBN";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaBN", maBN)
            };

            DataTable dataTable = DatabaseHelper.ExecuteQuery(query, parameters);
            return Convert.ToInt32(dataTable.Rows[0]["SoLuong"]) > 0;
        }
    }
}
