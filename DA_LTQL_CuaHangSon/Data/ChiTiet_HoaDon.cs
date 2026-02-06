using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Text;

namespace DA_LTQL_CuaHangSon.Data
{
    public class ChiTiet_HoaDon
    {
        public int ID { get; set; }

        public int HoaDonID { get; set; }

        public int BienTheSanPhamID { get; set; }

        public int SoLuongBan { get; set; }

        public decimal DonGia { get; set; }

        public decimal ThanhTien { get; set; }

        public virtual HoaDon HoaDon { get; set; } = null!;

        public virtual BienTheSanPham BienTheSanPham { get; set; } = null!;

    }
}
