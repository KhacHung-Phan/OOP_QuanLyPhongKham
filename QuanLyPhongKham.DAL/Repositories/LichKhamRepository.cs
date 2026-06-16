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
            TimeSpan gioKhamDaChuanHoa = ChuanHoaGioKham(gioKham);

            string query = @"
                SELECT COUNT(*)
                FROM LichKham
                WHERE MaBS = @MaBS
                  AND NgayKham = @NgayKham
                  AND DATEPART(HOUR, GioKham) = @Gio
                  AND DATEPART(MINUTE, GioKham) = @Phut";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaBS", maBS),
                new SqlParameter("@NgayKham", ngayKham.Date),
                new SqlParameter("@Gio", gioKhamDaChuanHoa.Hours),
                new SqlParameter("@Phut", gioKhamDaChuanHoa.Minutes)
            };

            DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);

            int count = Convert.ToInt32(dt.Rows[0][0]);
            return count > 0;
        }

        public int AddLichKham(int maBN, int maBS, DateTime ngayKham, TimeSpan gioKham, string trangThai)
        {
            TimeSpan gioKhamDaChuanHoa = ChuanHoaGioKham(gioKham);
            DateTime thoiDiemKham = ngayKham.Date.Add(gioKhamDaChuanHoa);

            if (thoiDiemKham < DateTime.Now)
            {
                throw new ArgumentException("Không được đặt lịch khám ở thời gian đã qua.");
            }

            if (IsTrungLich(maBS, ngayKham, gioKhamDaChuanHoa))
            {
                throw new ArgumentException("Không thể đặt 2 bệnh nhân cùng một bác sĩ trong cùng mốc thời gian.");
            }

            string query = @"
                INSERT INTO LichKham (MaBN, MaBS, NgayKham, GioKham, TrangThai)
                VALUES (@MaBN, @MaBS, @NgayKham, @GioKham, @TrangThai)";

            SqlParameter[] parameters =
            {
                new SqlParameter("@MaBN", maBN),
                new SqlParameter("@MaBS", maBS),
                new SqlParameter("@NgayKham", ngayKham.Date),
                new SqlParameter("@GioKham", gioKhamDaChuanHoa),
                new SqlParameter("@TrangThai", trangThai)
            };

            return DatabaseHelper.ExecuteNonQuery(query, parameters);
        }

        private TimeSpan ChuanHoaGioKham(TimeSpan gioKham)
        {
            return new TimeSpan(gioKham.Hours, gioKham.Minutes, 0);
        }

        public DataTable TimKiemLichKham(
    string tuKhoa,
    DateTime? tuNgay,
    DateTime? denNgay,
    string trangThai)
        {
            string query = @"
                SELECT
                    lk.MaLK AS [Mã lịch khám],
                    bn.Ten AS [Tên bệnh nhân],
                    bs.Ten AS [Tên bác sĩ],
                    bs.ChuyenKhoa AS [Chuyên khoa],
                    lk.NgayKham AS [Ngày khám],
                    lk.GioKham AS [Giờ khám],
                    lk.TrangThai AS [Trạng thái]
                FROM LichKham lk
                INNER JOIN BenhNhan bn ON lk.MaBN = bn.MaBN
                INNER JOIN BacSi bs ON lk.MaBS = bs.MaBS
                WHERE
                    (
                        @TuKhoa = N''
                        OR CAST(lk.MaLK AS NVARCHAR(20)) LIKE N'%' + @TuKhoa + N'%'
                        OR bn.Ten LIKE N'%' + @TuKhoa + N'%'
                        OR bs.Ten LIKE N'%' + @TuKhoa + N'%'
                        OR bs.ChuyenKhoa LIKE N'%' + @TuKhoa + N'%'
                    )
                    AND (@TuNgay IS NULL OR lk.NgayKham >= @TuNgay)
                    AND (@DenNgay IS NULL OR lk.NgayKham <= @DenNgay)
                    AND (@TrangThai = N'' OR lk.TrangThai = @TrangThai)
                ORDER BY lk.NgayKham DESC, lk.GioKham DESC;
            ";

            SqlParameter[] parameters =
            {
                new SqlParameter("@TuKhoa", SqlDbType.NVarChar)
                {
                    Value = string.IsNullOrWhiteSpace(tuKhoa)
                        ? string.Empty
                        : tuKhoa.Trim()
                },

                new SqlParameter("@TuNgay", SqlDbType.Date)
                {
                    Value = tuNgay.HasValue
                        ? (object)tuNgay.Value.Date
                        : DBNull.Value
                },

                new SqlParameter("@DenNgay", SqlDbType.Date)
                {
                    Value = denNgay.HasValue
                        ? (object)denNgay.Value.Date
                        : DBNull.Value
                },

                new SqlParameter("@TrangThai", SqlDbType.NVarChar)
                {
                    Value = string.IsNullOrWhiteSpace(trangThai)
                        ? string.Empty
                        : trangThai.Trim()
                }
            };

            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        public DataTable LayTatCaLichKham()
        {
            return TimKiemLichKham(
                string.Empty,
                null,
                null,
                string.Empty);
        }
    }
}
