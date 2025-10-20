using DAL.Models;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace BUS
{
    public class DiaPhuongService
    {
        // Khởi tạo đối tượng DB context
        private readonly QLTinhHinhDB _context;

        public DiaPhuongService()
        {
            _context = new QLTinhHinhDB();
        }

        // Lấy danh sách tất cả địa phương, bao gồm cả thông tin Trạng Thái liên quan
        public List<DiaPhuong> GetAll()
        {
            return _context.DiaPhuong.Include(dp => dp.TrangThai).ToList();
        }

        // Tìm một địa phương theo mã
        public DiaPhuong GetById(string maDP)
        {
            return _context.DiaPhuong.FirstOrDefault(dp => dp.MaDP == maDP);
        }

        // Thêm một địa phương mới
        public void Add(DiaPhuong dp)
        {
            _context.DiaPhuong.Add(dp);
            _context.SaveChanges();
        }

        // Cập nhật thông tin một địa phương
        public void Update(DiaPhuong dp)
        {
            var existingDp = _context.DiaPhuong.Find(dp.MaDP);
            if (existingDp != null)
            {
                existingDp.TenDP = dp.TenDP;
                existingDp.SoCaNhiemMoi = dp.SoCaNhiemMoi;
                existingDp.MaTT = dp.MaTT;
                _context.SaveChanges();
            }
        }
    }
}
