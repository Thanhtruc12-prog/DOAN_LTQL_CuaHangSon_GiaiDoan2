using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Text;

namespace DA_LTQL_CuaHangSon.Data
{
    public class ThuongHieu
    {
        public int ID { get; set; }

        public string TenThuongHieu { get; set; }

        public string? XuatXu { get; set; }

        public string? Logo { get; set; }

        public string? MoTa { get; set; }

        public virtual ObservableCollectionListSource<DongSanPham> DSDongSanPham { get; } = new();

    }
}
