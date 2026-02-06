using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Text;

namespace DA_LTQL_CuaHangSon.Data
{
    public class KhachHang
    {
        public int ID { get; set; }

        public string HoVaTen { get; set; }

        public string? DienThoai { get; set; }

        public string? DiaChi { get; set; }

        // null = chưa xác định
        // true = Nam
        // false = Nữ

        public bool? GioiTinh { get; set; }

        public int DiemTichLuy { get; set; }

        public DateTime NgayTao { get; set; }

        public virtual ObservableCollectionListSource<HoaDon> HoaDon { get; } = new();

    }
}
