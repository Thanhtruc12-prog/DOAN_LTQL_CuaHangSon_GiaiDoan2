using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Text;

namespace DA_LTQL_CuaHangSon.Data
{
    public class MauSac
    {
        public int ID { get; set; }
        public string TenMau { get; set; }

        public string MaHex { get; set; }


        // 1 Màu có thể có nhiều sản phẩm
        public virtual ObservableCollectionListSource<BienTheSanPham> BienTheSanPham { get; } = new();

    }
}
