using DAL.Models;
using System.Collections.Generic;
using System.Linq;

namespace BUS
{
    public class TrangThaiService
    {
        // Khởi tạo đối tượng DB context để làm việc với CSDL
        private readonly QLTinhHinhDB _context;

        public TrangThaiService()
        {
            _context = new QLTinhHinhDB();
        }

        // Lấy danh sách tất cả các trạng thái
        public List<TrangThai> GetAll()
        {
            return _context.TrangThai.ToList();
        }

        // Lấy một trạng thái theo mã
        public TrangThai GetById(int id)
        {
            return _context.TrangThai.FirstOrDefault(tt => tt.MaTT == id);
        }
    }
}

