using System;
using System.Collections.Generic;
using System.Linq;

namespace WindowsFormsApp2
{
    

    public class SinhVienDAL
    {
        // Sử dụng DataContext mặc định được tạo ra từ file DataClasses1.dbml của bạn
        private DataClasses1DataContext db;

        public SinhVienDAL(string connectionString)
        {
 
            db = new DataClasses1DataContext(connectionString);
        }

        public List<SinhVien> LayDanhSach()
        {
            return db.SinhViens.ToList();
        }

        public void ThemSinhVien(SinhVien svMoi)
        {
            if (db.SinhViens.Any(s => s.MaSV == svMoi.MaSV))
                throw new Exception("Mã sinh viên đã tồn tại!");

            db.SinhViens.InsertOnSubmit(svMoi);
            db.SubmitChanges();
        }

        public void SuaSinhVien(SinhVien svCapNhat)
        {
            var sv = db.SinhViens.FirstOrDefault(s => s.MaSV == svCapNhat.MaSV);
            if (sv == null)
                throw new Exception("Không tìm thấy sinh viên!");

            sv.TênSV = svCapNhat.TênSV;
            sv.gtinh = svCapNhat.gtinh;
            sv.sinhnhat = svCapNhat.sinhnhat;
            sv.Class = svCapNhat.Class;

            db.SubmitChanges();
        }

        public void XoaSinhVien(string maSV)
        {
            var sv = db.SinhViens.FirstOrDefault(s => s.MaSV == maSV);
            if (sv != null)
            {
                db.SinhViens.DeleteOnSubmit(sv);
                db.SubmitChanges();
            }
        }

        public List<SinhVien> TimKiem(string keyword)
        {
            keyword = keyword.ToLower();
            return db.SinhViens
                     .Where(s => s.TênSV.ToLower().Contains(keyword) || s.MaSV.ToLower().Contains(keyword))
                     .ToList();
        }
    }
}