using System;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyPhongKham.DAL.Repositories
{
    public class LichKhamRepository
    {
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
                    Value = string.IsNullOrWhiteSpace(tuKhoa) ? string.Empty : tuKhoa.Trim()
                },

                new SqlParameter("@TuNgay", SqlDbType.Date)
                {
                    Value = tuNgay.HasValue ? (object)tuNgay.Value.Date : DBNull.Value
                },

                new SqlParameter("@DenNgay", SqlDbType.Date)
                {
                    Value = denNgay.HasValue ? (object)denNgay.Value.Date : DBNull.Value
                },

                new SqlParameter("@TrangThai", SqlDbType.NVarChar)
                {
                    Value = string.IsNullOrWhiteSpace(trangThai) ? string.Empty : trangThai.Trim()
                }
            };

            return DatabaseHelper.ExecuteQuery(query, parameters);
        }

        public DataTable LayTatCaLichKham()
        {
            return TimKiemLichKham(string.Empty, null, null, string.Empty);
        }
    }
}