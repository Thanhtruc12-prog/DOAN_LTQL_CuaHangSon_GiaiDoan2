using DA_LTQL_CuaHangSon.Enums;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Text;

namespace DA_LTQL_CuaHangSon.Data
{
    public class PhieuNhap
    {
        public int ID { get; set; }

        public int NhaCungCapID { get; set; }

        public int NhanVienID { get; set; }
        public int? NguoiDuyetID { get; set; }
        

        public string MaPhieuNhap { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.Now;
        public DateTime? NgayCapNhat { get; set; }


        public decimal TongTien { get; set; }

        public TrangThaiPhieuNhap TrangThai { get; set; }
        public string? GhiChu { get; set; }

        public virtual NhaCungCap NhaCungCap { get; set; } = null!;
        public virtual NhanVien NhanVien { get; set; } = null!;
        public virtual NhanVien? NguoiDuyet { get; set; }
        public virtual ObservableCollectionListSource<ChiTiet_PhieuNhap> ChiTiet_PhieuNhap { get; } = new();
    }
}
