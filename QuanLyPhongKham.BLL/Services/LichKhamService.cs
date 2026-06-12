using System;
using System.Data;
using QuanLyPhongKham.DAL.Repositories;

namespace QuanLyPhongKham.BLL.Services
{
    public class LichKhamService
    {
        private readonly LichKhamRepository lichKhamRepository;

        public LichKhamService()
        {
            lichKhamRepository = new LichKhamRepository();
        }

        public DataTable TimKiemLichKham(
            string tuKhoa,
            DateTime? tuNgay,
            DateTime? denNgay,
            string trangThai)
        {
            if (tuNgay.HasValue && denNgay.HasValue && tuNgay.Value.Date > denNgay.Value.Date)
            {
                throw new ArgumentException("Từ ngày không được lớn hơn đến ngày.");
            }

            return lichKhamRepository.TimKiemLichKham(
                tuKhoa,
                tuNgay,
                denNgay,
                trangThai
            );
        }

        public DataTable LayTatCaLichKham()
        {
            return lichKhamRepository.LayTatCaLichKham();
        }
    }
}