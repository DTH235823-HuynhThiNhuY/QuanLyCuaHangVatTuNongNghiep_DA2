using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHangVatTuNongNghiep.Data
{
    public class QuanLyVatTuContext : DbContext
    {
        public QuanLyVatTuContext(DbContextOptions<QuanLyVatTuContext> options)
        : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<KhachHang> KhachHangs => Set<KhachHang>();
        public DbSet<NhaCungCap> NhaCungCaps => Set<NhaCungCap>();
        public DbSet<LoaiSanPham> LoaiSanPhams => Set<LoaiSanPham>();
        public DbSet<SanPham> SanPhams => Set<SanPham>();
        public DbSet<NhanVien> NhanViens => Set<NhanVien>();

        public DbSet<HoaDonBan> HoaDonBans => Set<HoaDonBan>();
        public DbSet<HoaDonBan_CT> HoaDonBanCTs => Set<HoaDonBan_CT>();

        public DbSet<HoaDonMua> HoaDonMuas => Set<HoaDonMua>();
        public DbSet<HoaDonMua_CT> HoaDonMua_CTs => Set<HoaDonMua_CT>();

        public DbSet<KhoHang> KhoHangs => Set<KhoHang>();
        public DbSet<LichSuKho> LichSuKhos => Set<LichSuKho>();

        public DbSet<PhieuThanhToan> PhieuThanhToans => Set<PhieuThanhToan>();
        public DbSet<BaoCaoDoanhThu> BaoCaoDoanhThus => Set<BaoCaoDoanhThu>();
        public DbSet<SanPhamHetHan> SanPhamHetHans => Set<SanPhamHetHan>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            ConfigureUser(modelBuilder);
            ConfigureHoaDon(modelBuilder);
            ConfigureHoaDonBanCT(modelBuilder);
            ConfigurePhieuNhap(modelBuilder);
            ConfigurePhieuNhapCT(modelBuilder);
            ConfigureSanPham(modelBuilder);
        }

        private void ConfigureUser(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .HasKey(u => u.Username);
        }
        private void ConfigureHoaDon(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<HoaDonBan>()
              .HasKey(h => h.HoaDonBanID);

            modelBuilder.Entity<HoaDonBan>()
              .HasOne(h => h.KhachHang)
              .WithMany()
              .HasForeignKey(h => h.KhachHangID);

            modelBuilder.Entity<HoaDonBan>()
              .HasOne(h => h.NhanVien)
              .WithMany()
              .HasForeignKey(h => h.NhanVienID);
        }
        private void ConfigureHoaDonBanCT(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<HoaDonBan_CT>()
              .HasKey(ct => ct.ID);

            modelBuilder.Entity<HoaDonBan_CT>()
              .HasOne(ct => ct.HoaDonBan)
              .WithMany(h => h.HoaDonBan_CT)
              .HasForeignKey(ct => ct.HoaDonID);

            modelBuilder.Entity<HoaDonBan_CT>()
              .HasOne(ct => ct.SanPham)
              .WithMany()
              .HasForeignKey(ct => ct.SanPhamID);
        }
        private void ConfigurePhieuNhap(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<HoaDonMua>()
              .HasKey(p => p.HoaDonMuaID);

            modelBuilder.Entity<HoaDonMua>()
              .HasOne(p => p.NhaCungCap)
              .WithMany()
              .HasForeignKey(p => p.NhaCungCapID);
        }
        private void ConfigurePhieuNhapCT(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<HoaDonMua_CT>()
              .HasKey(ct => ct.ID);

            modelBuilder.Entity<HoaDonMua_CT>()
              .HasOne(ct => ct.HoaDonMua)
              .WithMany(p => p.HoaDonMua_ChiTiet)
              .HasForeignKey(ct => ct.HoaDonMuaID);

            modelBuilder.Entity<HoaDonMua_CT>()
              .HasOne(ct => ct.SanPham)
              .WithMany()
              .HasForeignKey(ct => ct.SanPhamID);
        }
        private void ConfigureSanPham(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SanPham>()
              .HasKey(sp => sp.SanPhamID);

            modelBuilder.Entity<SanPham>()
              .HasOne(sp => sp.LoaiSanPham)
              .WithMany()
              .HasForeignKey(sp => sp.LoaiSanPhamID);

            modelBuilder.Entity<SanPham>()
              .HasOne(sp => sp.NhaCungCap)
              .WithMany()
              .HasForeignKey(sp => sp.NhaCungCapID);
        }
    }
}
