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

            if (string.IsNullOrWhiteSpace(trieuChung))
            {
                throw new Exception("Vui lòng nhập triệu chứng.");
            }

            if (string.IsNullOrWhiteSpace(chanDoan))
            {
                throw new Exception("Vui lòng nhập chẩn đoán.");
            }

            if (string.IsNullOrWhiteSpace(donThuoc))
            {
                throw new Exception("Vui lòng nhập đơn thuốc.");
            }

            if (phieuKhamRepository.KiemTraLichKhamDaCoPhieu(maLK))
            {
                throw new Exception("Lịch khám này đã có phiếu khám.");
            }

            bool daThemPhieu = phieuKhamRepository.AddPhieuKham(
                maLK,
                trieuChung.Trim(),
                chanDoan.Trim(),
                donThuoc.Trim(),
                string.IsNullOrWhiteSpace(ghiChu) ? null : ghiChu.Trim()) > 0;

            if (daThemPhieu)
            {
                phieuKhamRepository.CapNhatTrangThaiLichKham(maLK, "Đã khám");
            }

            return daThemPhieu;
        }
    }
}
