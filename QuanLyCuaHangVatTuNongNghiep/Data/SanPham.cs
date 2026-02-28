using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHangVatTuNongNghiep.Data
{
    public class SanPham
    {
        [Key]
        public int ID { get; set; }
        [Required, MaxLength(200)]
        public string TenSanPham { get; set; } = null!;
        [MaxLength(250)]
        public int LoaiSanPhamID { get; set; }
        public string DonViTinh { get; set; } = null!;
        public decimal GiaNhap { get; set; }
        public decimal GiaBan { get; set; }
        public DateTime HanSuDung { get; set; }
        public int NhaCungCapID { get; set; }
        public int SoLuongTon { get; set; }
        public string TrangThai { get; set; } = null!;

        public virtual LoaiSanPham LoaiSanPham { get; set; } = null!;
        public virtual NhaCungCap NhaCungCap { get; set; } = null!;
        public virtual ObservableCollectionListSource<HoaDonBan_CT> HoaDonBan_CTs { get; } = new();
        public virtual ObservableCollectionListSource<HoaDonMua_CT> HoaDonMua_CTs { get; } = new();
    }
}
