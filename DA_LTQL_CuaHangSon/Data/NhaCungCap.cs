using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Text;

namespace DA_LTQL_CuaHangSon.Data
{
    // Bảng nhà cung cấp
    public class NhaCungCap
    {
       
        public int ID {  get; set; }

        public string TenNhaCungCap {  get; set; }

        public string? DiaChi { get; set; }

        public string? SoDienThoai { get; set; }

        public virtual ObservableCollectionListSource<PhieuNhap> PhieuNhap { get; } = new();
    }
}
