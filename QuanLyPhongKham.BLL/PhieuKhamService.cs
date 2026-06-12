using System;
using System.Data;
using QuanLyPhongKham.DAL.Repositories;

namespace QuanLyPhongKham.BLL
{
    public class PhieuKhamService
    {
        private readonly PhieuKhamRepository phieuKhamRepository;

        public PhieuKhamService()
        {
            phieuKhamRepository = new PhieuKhamRepository();
        }

        public DataTable GetAllLichKham()
        {
            return phieuKhamRepository.GetAllLichKham();
        }

        public DataTable GetAllPhieuKham()
        {
            return phieuKhamRepository.GetAllPhieuKham();
        }

        public bool AddPhieuKham(int maLK, string trieuChung, string chanDoan, string donThuoc, string ghiChu)
        {
            if (maLK <= 0)
            {
                throw new Exception("Vui lòng chọn lịch khám.");
            }

            if (phieuKhamRepository.KiemTraLichKhamDaCoPhieu(maLK))
            {
                throw new Exception("Lịch khám này đã có phiếu khám.");
            }

            return phieuKhamRepository.AddPhieuKham(maLK, trieuChung, chanDoan, donThuoc, ghiChu) > 0;
        }
    }
}