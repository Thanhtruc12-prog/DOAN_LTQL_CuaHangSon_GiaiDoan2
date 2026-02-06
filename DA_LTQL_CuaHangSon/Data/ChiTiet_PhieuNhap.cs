using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Text;

namespace DA_LTQL_CuaHangSon.Data
{
    public class ChiTiet_PhieuNhap
    {
        public int ID { get; set; }

        public int PhieuNhapID { get; set; }

        public int BienTheSanPhamID {get; set;}

        public int SoLuong { get; set; }

        public decimal DonGiaNhap { get; set; }

        public decimal ThanhTien { get; set; } // SoLuong * DonGiaNhap


        public virtual PhieuNhap PhieuNhap { get; set; } = null!;

        public virtual BienTheSanPham BienTheSanPham { get; set; } = null!;





    }
}
