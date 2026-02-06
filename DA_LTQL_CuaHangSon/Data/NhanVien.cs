using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace DA_LTQL_CuaHangSon.Data
{
    public class NhanVien
    {
        public int ID { get; set; }

        public string HoVaTen { get; set; }

        public int? TaiKhoanID { get; set; } // Mỗi tài khoản thuộc về 1 nhân viên. Nhưng không phải nhân viên nào cũng cần phải có tài khoản

        public bool HoatDong { get; set; }// true = Hoat Dong; false = Khong Hoat Dong
        public DateTime NgayTao { get; set; } = DateTime.Now;
        public DateTime? NgayCapNhat { get; set; }

        public string? DienThoai { get; set; }// Có thể null

        public string? DiaChi { get; set; }// Có thể null


        public virtual ObservableCollectionListSource<PhieuNhap> PhieuNhapDaTao { get; } = new();
        public virtual ObservableCollectionListSource<PhieuNhap> PhieuNhapDaDuyet { get; } = new();
        public virtual ObservableCollectionListSource<HoaDon> HoaDon { get; } = new();

    }
}
