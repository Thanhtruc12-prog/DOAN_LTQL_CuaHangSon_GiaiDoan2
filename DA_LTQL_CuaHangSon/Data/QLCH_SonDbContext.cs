using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using System.Configuration;

namespace DA_LTQL_CuaHangSon.Data
{
    public class QLCH_SonDbContext :DbContext
    {
        
        // NHÓM 1: SẢN PHẨM & DANH MỤC
        public DbSet<ThuongHieu> ThuongHieu { get; set; }
        public DbSet<LoaiSanPham> LoaiSanPham { get; set; }
        public DbSet<DongSanPham> DongSanPham { get; set; }
        public DbSet<SanPham> SanPham { get; set; }
        public DbSet<BienTheSanPham> BienTheSanPham { get; set; }
        public DbSet<MauSac> MauSac { get; set; }


        // NHÓM 2: CON NGƯỜI, ĐỐI TƯỢNG KINH DOANH

        public DbSet<NhanVien> NhanVien { get; set; }
        public DbSet<KhachHang> KhachHang { get; set; }
        public DbSet<NhaCungCap> NhaCungCap { get; set; }


        // NHÓM 3: GIAO DỊCH & CHỨNG TỪ
        public DbSet<HoaDon> HoaDon { get; set; }
        public DbSet<PhieuNhap> PhieuNhap { get; set; }
        public DbSet<ChiTiet_HoaDon> ChiTiet_HoaDon { get; set; }
        public DbSet<ChiTiet_PhieuNhap> ChiTiet_PhieuNhap { get; set; }

        // NHÓM 4: HỆ THỐNG & LOG
        public DbSet<VaiTro> VaiTro { get; set; }
        public DbSet<PhanQuyen> PhanQuyen { get; set; }
        public DbSet<TaiKhoan> TaiKhoan { get; set; }
        public DbSet<LichSu_NhapXuat_SanPham> LichSu_NhapXuat_SanPham { get; set; }

        // Contructor(hàm tạo không tham số)
        public QLCH_SonDbContext()
        { }

        // Contructor(hàm tạo) với option
        public QLCH_SonDbContext (DbContextOptions<QLCH_SonDbContext> options)
             : base(options)
        { }


        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                var connectionString = ConfigurationManager.ConnectionStrings["QLCH_SonConnection"]?.ConnectionString;
                if (string.IsNullOrEmpty(connectionString))
                {
                    throw new InvalidOperationException("Không tìm thấy connection string 'QLCH_SonConnection'");
                }
                optionsBuilder.UseSqlServer(connectionString);
            }
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<PhieuNhap>()
                .HasOne(p => p.NhanVien)
                .WithMany(nv => nv.PhieuNhapDaTao)
                .HasForeignKey(p => p.NhanVienID)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<PhieuNhap>()
                .HasOne(p => p.NguoiDuyet)
                .WithMany(nv => nv.PhieuNhapDaDuyet)
                .HasForeignKey(p => p.NguoiDuyetID)
                .OnDelete(DeleteBehavior.Restrict);
        }


    }
}
