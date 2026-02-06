using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Security.AccessControl;
using System.Text;

namespace DA_LTQL_CuaHangSon.Data
{
    public class BienTheSanPham
    {
        // Biến thể này không có tên vì cùng tên với sản phẩm sẽ có những biến thể khác nhau và các biến thể phân biệt bởi màu sắc
        public int ID { get; set; }

        public int SanPhamID { get; set; }

        public int MauSacID { get; set; }

        public decimal DonGia { get; set; }

        public int SoLuongTon { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.Now;
        public DateTime? NgayCapNhat { get; set; }
        public string? HinhAnh { get; set; }
        public string? MoTa { get; set; }

        public virtual SanPham SanPham { get; set; } = null!;
        public virtual MauSac MauSac { get; set; } = null!;

        public virtual ObservableCollectionListSource<ChiTiet_HoaDon> ChiTiet_HoaDon { get; } = new();
        public virtual ObservableCollectionListSource<ChiTiet_PhieuNhap> ChiTiet_PhieuNhap { get; } = new();

        public virtual ObservableCollectionListSource<LichSu_NhapXuat_SanPham> LichSu_NhapXuat_SanPham { get; } = new();

    }
}
