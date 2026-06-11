using QuanLyPhongKham.DAL.Entities;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyPhongKham.DAL.Repositories
{
    public class BacSiRepository : IBacSiRepository
    {
        public IEnumerable<BacSi> GetAll()
        {
            var danhSach = new List<BacSi>();
            string query = "SELECT * FROM BacSi";
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(query);
                foreach (DataRow row in dt.Rows)
                {
                    danhSach.Add(new BacSi
                    {
                        MaBacSi = Convert.ToInt32(row["MaBacSi"]),
                        HoTen = row["HoTen"] != DBNull.Value ? row["HoTen"].ToString() : "",
                        ChuyenKhoa = row["ChuyenKhoa"] != DBNull.Value ? row["ChuyenKhoa"].ToString() : "",
                        SoDienThoai = row["SoDienThoai"] != DBNull.Value ? row["SoDienThoai"].ToString() : "",
                        Email = row["Email"] != DBNull.Value ? row["Email"].ToString() : ""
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
            string query = "SELECT * FROM BacSi WHERE MaBacSi = @id";
            SqlParameter[] parameters = { new SqlParameter("@id", id) };
            try
            {
                DataTable dt = DatabaseHelper.ExecuteQuery(query, parameters);
                if (dt.Rows.Count == 0) return null;
                DataRow row = dt.Rows[0];
                return new BacSi
                {
                    MaBacSi = Convert.ToInt32(row["MaBacSi"]),
                    HoTen = row["HoTen"] != DBNull.Value ? row["HoTen"].ToString() : "",
                    ChuyenKhoa = row["ChuyenKhoa"] != DBNull.Value ? row["ChuyenKhoa"].ToString() : "",
                    SoDienThoai = row["SoDienThoai"] != DBNull.Value ? row["SoDienThoai"].ToString() : "",
                    Email = row["Email"] != DBNull.Value ? row["Email"].ToString() : ""
                };
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi lấy bác sĩ theo ID: " + ex.Message);
            }
        }

        public void Add(BacSi bacSi)
        {
            string query = @"INSERT INTO BacSi (HoTen, ChuyenKhoa, SoDienThoai, Email) 
                             VALUES (@hoTen, @chuyenKhoa, @sdt, @email)";
            SqlParameter[] parameters = {
                new SqlParameter("@hoTen", bacSi.HoTen ?? ""),
                new SqlParameter("@chuyenKhoa", bacSi.ChuyenKhoa ?? ""),
                new SqlParameter("@sdt", bacSi.SoDienThoai ?? ""),
                new SqlParameter("@email", bacSi.Email ?? "")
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
            string query = @"UPDATE BacSi 
                             SET HoTen = @hoTen, ChuyenKhoa = @chuyenKhoa, 
                                 SoDienThoai = @sdt, Email = @email 
                             WHERE MaBacSi = @id";
            SqlParameter[] parameters = {
                new SqlParameter("@id", bacSi.MaBacSi),
                new SqlParameter("@hoTen", bacSi.HoTen ?? ""),
                new SqlParameter("@chuyenKhoa", bacSi.ChuyenKhoa ?? ""),
                new SqlParameter("@sdt", bacSi.SoDienThoai ?? ""),
                new SqlParameter("@email", bacSi.Email ?? "")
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
            string query = "DELETE FROM BacSi WHERE MaBacSi = @id";
            SqlParameter[] parameters = { new SqlParameter("@id", id) };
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
