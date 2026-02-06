using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Text;

namespace DA_LTQL_CuaHangSon.Data
{
    public class LoaiSanPham
    {
        public int ID {  get; set; }
        public string TenLoai { get; set; }


        public virtual ObservableCollectionListSource<DongSanPham> DSDongSanPham { get; } = new();


    }
}
