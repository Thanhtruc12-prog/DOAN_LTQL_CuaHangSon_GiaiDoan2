using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Text;

namespace DA_LTQL_CuaHangSon.Data
{
    public class VaiTro
    {
        public int ID { get; set; }
        public string TenVaiTro { get; set; }

        //public bool HoatDong { get; set; } = true;

        public virtual ObservableCollectionListSource<TaiKhoan> TaiKhoan { get; } = new();
        public virtual ObservableCollectionListSource<PhanQuyen> PhanQuyen { get; } = new();

    }
}
