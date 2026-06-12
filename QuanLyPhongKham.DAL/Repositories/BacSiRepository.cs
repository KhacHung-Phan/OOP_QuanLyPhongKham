using QuanLyPhongKham.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyPhongKham.DAL.Repositories
{
    public class BacSiRepository : IBacSiRepository
    {
        public IEnumerable<BacSi> GetAll()
        {
            var danhSach = new List<BacSi>();

            string query = @"
                SELECT 
                    MaBS,
                    Ten,
                    ChuyenKhoa,
                    SoDienThoai
                FROM BacSi
                ORDER BY MaBS DESC";

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(query);

                foreach (DataRow row in dt.Rows)
                {
                    danhSach.Add(new BacSi
                    {
                        MaBacSi = Convert.ToInt32(row["MaBS"]),
                        HoTen = row["Ten"] != DBNull.Value ? row["Ten"].ToString() : "",
                        ChuyenKhoa = row["ChuyenKhoa"] != DBNull.Value ? row["ChuyenKhoa"].ToString() : "",
                        SoDienThoai = row["SoDienThoai"] != DBNull.Value ? row["SoDienThoai"].ToString() : "",
                        Email = ""
                    });
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy danh sách bác sĩ: " + ex.Message);
            }

            return danhSach;
        }

        public BacSi GetById(int id)
        {
            string query = @"
                SELECT 
                    MaBS,
                    Ten,
                    ChuyenKhoa,
                    SoDienThoai
                FROM BacSi
                WHERE MaBS = @id";

            SqlParameter[] parameters =
            {
                new SqlParameter("@id", id)
            };

            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);

                if (dt.Rows.Count == 0)
                    return null;

                DataRow row = dt.Rows[0];

                return new BacSi
                {
                    MaBacSi = Convert.ToInt32(row["MaBS"]),
                    HoTen = row["Ten"] != DBNull.Value ? row["Ten"].ToString() : "",
                    ChuyenKhoa = row["ChuyenKhoa"] != DBNull.Value ? row["ChuyenKhoa"].ToString() : "",
                    SoDienThoai = row["SoDienThoai"] != DBNull.Value ? row["SoDienThoai"].ToString() : "",
                    Email = ""
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy bác sĩ theo ID: " + ex.Message);
            }
        }

        public void Add(BacSi bacSi)
        {
            string query = @"
                INSERT INTO BacSi (Ten, ChuyenKhoa, SoDienThoai)
                VALUES (@ten, @chuyenKhoa, @soDienThoai)";

            SqlParameter[] parameters =
            {
                new SqlParameter("@ten", bacSi.HoTen ?? ""),
                new SqlParameter("@chuyenKhoa", bacSi.ChuyenKhoa ?? ""),
                new SqlParameter("@soDienThoai", bacSi.SoDienThoai ?? "")
            };

            try
            {
                DatabaseHelper.ExecuteNonQuery(query, parameters);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm bác sĩ: " + ex.Message);
            }
        }

        public void Update(BacSi bacSi)
        {
            string query = @"
                UPDATE BacSi
                SET 
                    Ten = @ten,
                    ChuyenKhoa = @chuyenKhoa,
                    SoDienThoai = @soDienThoai
                WHERE MaBS = @id";

            SqlParameter[] parameters =
            {
                new SqlParameter("@id", bacSi.MaBacSi),
                new SqlParameter("@ten", bacSi.HoTen ?? ""),
                new SqlParameter("@chuyenKhoa", bacSi.ChuyenKhoa ?? ""),
                new SqlParameter("@soDienThoai", bacSi.SoDienThoai ?? "")
            };

            try
            {
                DatabaseHelper.ExecuteNonQuery(query, parameters);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi sửa bác sĩ: " + ex.Message);
            }
        }

        public void Delete(int id)
        {
            string query = "DELETE FROM BacSi WHERE MaBS = @id";

            SqlParameter[] parameters =
            {
                new SqlParameter("@id", id)
            };

            try
            {
                DatabaseHelper.ExecuteNonQuery(query, parameters);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa bác sĩ: " + ex.Message);
            }
        }
    }
}