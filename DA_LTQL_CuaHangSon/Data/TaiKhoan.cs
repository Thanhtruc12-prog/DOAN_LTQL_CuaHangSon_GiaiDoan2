using System;
using System.Collections.Generic;
using System.Text;

namespace DA_LTQL_CuaHangSon.Data
{
    public class TaiKhoan
    {
        public int ID {  get; set; }

        public string TenDangNhap { get; set; }

        public string MatKhau { get; set; }

        public int NhanVienID { get; set; }
        
        public int VaiTroID { get; set; }

        public DateTime NgayTao { get; set; }

        public DateTime? LanDangNhapCuoi { get; set; }

        public virtual NhanVien NhanVien { get; set; } = null!;

        public virtual VaiTro VaiTro { get; set; } = null!;

    }
}
