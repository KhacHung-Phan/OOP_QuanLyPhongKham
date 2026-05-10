using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace QuanLyPhongKham.DAL.Repositories
{
    public class DatabaseHelper
    {
        // Biến chỉ đọc để lưu chuỗi kết nối, được lấy từ App.config một lần duy nhất.
        private static readonly string connectionString;

        // Constructor tĩnh (static constructor). Nó sẽ tự động chạy ĐÚNG MỘT LẦN
        // khi bất kỳ thành viên nào của class được sử dụng lần đầu tiên.
        static DatabaseHelper()
        {
            // Lấy chuỗi kết nối từ file App.config của project GUI
            string connStrFromConfig = ConfigurationManager.ConnectionStrings["QuanLyPhongKhamDB"]?.ConnectionString;

            if (string.IsNullOrEmpty(connStrFromConfig))
            {
                throw new Exception("Không tìm thấy chuỗi kết nối 'QuanLyPhongKhamDB' trong file App.config.");
            }
            connectionString = connStrFromConfig;
        }

        // Phương thức này dành cho các câu lệnh SQL không trả về dữ liệu (INSERT, UPDATE, DELETE)
        public static int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                conn.Open();
                return cmd.ExecuteNonQuery(); // Trả về số dòng bị ảnh hưởng
            }
        }

        // Phương thức này dành cho các câu lệnh SELECT, trả về DataTable
        public static DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                if (parameters != null)
                {
                    cmd.Parameters.AddRange(parameters);
                }
                DataTable dt = new DataTable();
                adapter.Fill(dt); // Đổ dữ liệu từ database vào DataTable
                return dt;
            }
        }
    }
}