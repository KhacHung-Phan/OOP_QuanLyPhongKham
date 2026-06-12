using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyPhongKham.DAL.Repositories
{
    public class LichKhamRepository
    {
        public DataTable GetAllBenhNhan()
        {
            string query = @"
                SELECT MaBN, Ten
                FROM BenhNhan
                ORDER BY Ten";

            return DatabaseHelper.ExecuteQuery(query);
        }

        public DataTable GetAllBacSi()
        {
            string query = @"
                SELECT MaBS, Ten, ChuyenKhoa
                FROM BacSi
                ORDER BY Ten";

            return DatabaseHelper.ExecuteQuery(query);
        }

        public DataTable GetAllLichKham()
        {
            string query = @"
                SELECT 
                    lk.MaLK,
                    bn.Ten AS TenBenhNhan,
                    bs.Ten AS TenBacSi,
                    lk.NgayKham,
                    lk.GioKham,
                    lk.TrangThai
                FROM LichKham lk
                INNER JOIN BenhNhan bn ON lk.MaBN = bn.MaBN
                INNER JOIN BacSi bs ON lk.MaBS = bs.MaBS
                ORDER BY lk.NgayKham DESC, lk.GioKham DESC";

            return DatabaseHelper.ExecuteQuery(query);
        }

        public bool IsTrungLich(int maBS, DateTime ngayKham, TimeSpan gioKham)
        {
            string query = @"
                SELECT COUNT(*)
                FROM LichKham
                WHERE MaBS = @MaBS
                  AND NgayKham = @NgayKham
                  AND GioKham = @GioKham";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaBS", maBS),
                new SqlParameter("@NgayKham", ngayKham.Date),
                new SqlParameter("@GioKham", gioKham)
            };

            DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);

            int count = Convert.ToInt32(dt.Rows[0][0]);
            return count > 0;
        }

        public int AddLichKham(int maBN, int maBS, DateTime ngayKham, TimeSpan gioKham, string trangThai)
        {
            string query = @"
                INSERT INTO LichKham (MaBN, MaBS, NgayKham, GioKham, TrangThai)
                VALUES (@MaBN, @MaBS, @NgayKham, @GioKham, @TrangThai)";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaBN", maBN),
                new SqlParameter("@MaBS", maBS),
                new SqlParameter("@NgayKham", ngayKham.Date),
                new SqlParameter("@GioKham", gioKham),
                new SqlParameter("@TrangThai", trangThai)
            };

            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }
    }
}