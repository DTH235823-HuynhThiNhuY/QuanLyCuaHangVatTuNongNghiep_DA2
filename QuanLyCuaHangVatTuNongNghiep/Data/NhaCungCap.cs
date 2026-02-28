using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHangVatTuNongNghiep.Data
{
    public class NhaCungCap
    {
        [Key]
        public int NhaCungCapID { get; set; }
        [Required, MaxLength(150)]
        public string TenNhaCungCap { get; set; } = null!;
        [MaxLength(20)]
        public string SoDienThoai { get; set; } = null!;
        [MaxLength(250)]
        public string? DiaChi { get; set; }
        [MaxLength(250)]
        public string Email { get; set; } = null!;
        [MaxLength(250)]
        public string? GhiChu { get; set; }
        public virtual ObservableCollectionListSource<SanPham> SanPhams { get; } = new();
        public virtual ObservableCollectionListSource<HoaDonMua> HoaDonMuas { get; } = new();
    }
}
