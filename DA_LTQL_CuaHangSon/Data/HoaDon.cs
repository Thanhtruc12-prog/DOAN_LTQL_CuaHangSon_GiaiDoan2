using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Text;

namespace DA_LTQL_CuaHangSon.Data
{
    public class HoaDon
    {
        public int ID { get; set; }
        public int KhachHangID { get; set; }

        public int NhanVienID { get; set; }

        public string MaHoaDon { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.Now;
        public DateTime? NgayCapNhat { get; set; }

        public decimal TongTien { get; set; }

        public decimal? PhanTramGiamGia { get; set; }

        public decimal ThanhTien { get; set; }// Tong Tien - Tien Giam Gia

        public string? GhiChu { get; set; }

        public virtual KhachHang KhachHang { get; set; } = null!;

        public virtual NhanVien NhanVien { get; set; } = null!;

        public virtual ObservableCollectionListSource<ChiTiet_HoaDon> ChiTiet_HoaDon { get; } = new();

    }
}
