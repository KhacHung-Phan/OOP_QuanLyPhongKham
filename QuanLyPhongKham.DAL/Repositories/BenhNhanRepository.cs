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

        public int Delete(int maBN)
        {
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
    }
}