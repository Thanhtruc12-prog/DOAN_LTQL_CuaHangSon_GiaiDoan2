using System;
using System.Collections.Generic;
using System.Text;

namespace DA_LTQL_CuaHangSon.Data
{
    public class PhanQuyen
    {
        public int ID { get; set; }

        public int VaiTroID {get; set;}
        public string PhanHe { get; set; }

        public bool DuocXem { get; set; } = false;

        public bool DuocTao { get; set; } = false;

        public bool DuocSua { get; set; } = false;

        public bool DuocXoa { get; set; } = false;

        public virtual VaiTro VaiTro { get; set; } = null!;
    }
}
