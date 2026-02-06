using System;
using System.Collections.Generic;
using System.Text;
using DA_LTQL_CuaHangSon.Enums;
namespace DA_LTQL_CuaHangSon.Data
{
    public class LichSu_NhapXuat_SanPham
    {
        public int ID { get; set; }

        public int? NhanVienID { get; set; }

        public int BienTheSanPhamID { get; set; }

        public int? ChiTiet_PhieuNhapID { get; set; }

        public int? ChiTiet_HoaDonID { get; set; }

        public DateTime NgayGiaoDich { get; set; }
        public LoaiGiaoDich GiaoDich { get; set; }

        public int SoLuong { get; set; } // +20, -5

        public int SoLuongTruocGD { get; set; }

        public int SoLuongSauGD { get; set; }

        public string? GhiChu { get; set; }



        public virtual BienTheSanPham BienTheSanPham { get; set; } = null!;
        public virtual ChiTiet_HoaDon? ChiTiet_HoaDon { get; set; }
        public virtual ChiTiet_PhieuNhap? ChiTietPhieuNhap { get; set; }

        public virtual NhanVien? NhanVien { get; set; }




    }
}
