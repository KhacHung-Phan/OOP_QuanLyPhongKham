using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyPhongKham.DAL.Repositories
{
    public class PhieuKhamRepository
    {
        public DataTable GetAllLichKham()
        {
            try
            {
                string query = @"
                    SELECT MaLK, MaBN, MaBS, NgayKham, GioKham, TrangThai
                    FROM LichKham";

                return DatabaseHelper.ExecuteQuery(query);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi lấy danh sách lịch khám: " + ex.Message);
            }
        }

        public DataTable GetAllPhieuKham()
        {
            try
            {
                string query = @"
                    SELECT MaPK, MaLK, TrieuChung, ChanDoan, DonThuoc, GhiChu
                    FROM PhieuKham";

                return DatabaseHelper.ExecuteQuery(query);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi lấy danh sách phiếu khám: " + ex.Message);
            }
        }

        public bool KiemTraLichKhamDaCoPhieu(int maLK)
        {
            try
            {
                string query = @"
                    SELECT COUNT(*) AS SoLuong
                    FROM PhieuKham
                    WHERE MaLK = @MaLK";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@MaLK", maLK)
                };

                DataTable dataTable = DatabaseHelper.ExecuteQuery(query, parameters);

                return Convert.ToInt32(dataTable.Rows[0]["SoLuong"]) > 0;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi kiểm tra phiếu khám: " + ex.Message);
            }
        }

        public int AddPhieuKham(int maLK, string trieuChung, string chanDoan, string donThuoc, string ghiChu)
        {
            try
            {
                string query = @"
                    INSERT INTO PhieuKham (MaLK, TrieuChung, ChanDoan, DonThuoc, GhiChu)
                    VALUES (@MaLK, @TrieuChung, @ChanDoan, @DonThuoc, @GhiChu)";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@MaLK", maLK),
                    new SqlParameter("@TrieuChung", trieuChung),
                    new SqlParameter("@ChanDoan", chanDoan),
                    new SqlParameter("@DonThuoc", donThuoc),
                    new SqlParameter("@GhiChu", string.IsNullOrWhiteSpace(ghiChu) ? (object)DBNull.Value : ghiChu)
                };

                return DatabaseHelper.ExecuteNonQuery(query, parameters);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi thêm phiếu khám: " + ex.Message);
            }
        }

        public int CapNhatTrangThaiLichKham(int maLK, string trangThai)
        {
            try
            {
                string query = @"
                    UPDATE LichKham
                    SET TrangThai = @TrangThai
                    WHERE MaLK = @MaLK";

                SqlParameter[] parameters =
                {
                    new SqlParameter("@MaLK", maLK),
                    new SqlParameter("@TrangThai", trangThai)
                };

                return DatabaseHelper.ExecuteNonQuery(query, parameters);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi cập nhật trạng thái lịch khám: " + ex.Message);
            }
        }
    }
}
