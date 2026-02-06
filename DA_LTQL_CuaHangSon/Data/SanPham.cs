using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Text;

namespace DA_LTQL_CuaHangSon.Data
{
    public class SanPham
    {
        public int ID {  get; set; }

        public int DongSanPhamID { get; set; }
        
        public string TenSanPham { get; set; }

        public DateTime NgayTao { get; set; } = DateTime.Now;
        public DateTime? NgayCapNhat { get; set; }

        public string? HinhAnh { get; set; }

        public string? MoTa { get; set; }

        

        // 1 Dòng sẽ có nhiều sản phẩm 
        public virtual DongSanPham DongSanPham { get; set; } = null!;

        public virtual ObservableCollectionListSource<BienTheSanPham> BienTheSanPham { get; } = new();

    }
}
