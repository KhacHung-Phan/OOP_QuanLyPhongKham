using QuanLyPhongKham.DAL.Entities;
using QuanLyPhongKham.DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyPhongKham.BLL.Services
{
    public class BacSiService
    {
        private readonly IBacSiRepository _repository;

        public BacSiService()
        {
            _repository = new BacSiRepository();
        }

        public IEnumerable<BacSi> GetAll()
        {
            try
            {
                return _repository.GetAll();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi lấy danh sách: " + ex.Message);
            }
        }

        public BacSi GetById(int id)
        {
            try
            {
                return _repository.GetById(id);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi lấy bác sĩ: " + ex.Message);
            }
        }

        public void Add(BacSi bacSi)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(bacSi.HoTen))
                throw new Exception("Họ tên bác sĩ không được để trống.");
            if (bacSi.HoTen.Length > 100)
                throw new Exception("Họ tên không được vượt quá 100 ký tự.");

            try
            {
                _repository.Add(bacSi);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi thêm bác sĩ: " + ex.Message);
            }
        }

        public void Update(BacSi bacSi)
        {
            // Validation
            if (bacSi.MaBacSi <= 0)
                throw new Exception("Mã bác sĩ không hợp lệ.");
            if (string.IsNullOrWhiteSpace(bacSi.HoTen))
                throw new Exception("Họ tên bác sĩ không được để trống.");
            if (bacSi.HoTen.Length > 100)
                throw new Exception("Họ tên không được vượt quá 100 ký tự.");

            try
            {
                _repository.Update(bacSi);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi cập nhật bác sĩ: " + ex.Message);
            }
        }

        public void Delete(int id)
        {
            if (id <= 0)
                throw new Exception("Mã bác sĩ không hợp lệ.");

            try
            {
                _repository.Delete(id);
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi xóa bác sĩ: " + ex.Message);
            }
        }
    }
}
