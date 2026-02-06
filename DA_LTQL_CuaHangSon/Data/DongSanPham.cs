using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Text;

namespace DA_LTQL_CuaHangSon.Data
{
    public class DongSanPham
    {
        public int ID { get; set; }
        
        public int ThuongHieuID { get; set; }

        public int LoaiSanPhamID { get; set; }
        public string TenDongSanPham { get; set; }

        public string? MoTa { get; set; }

        public virtual ThuongHieu ThuongHieu { get; set; } = null!;

        public virtual LoaiSanPham LoaiSanPham { get; set; } = null!;

        public virtual ObservableCollectionListSource<SanPham> SanPham { get; } = new();
    }
}
