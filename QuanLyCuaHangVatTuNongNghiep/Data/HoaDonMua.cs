using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHangVatTuNongNghiep.Data
{
    public class HoaDonMua
    {
        [Key]
        public int HoaDonMuaID { get; set; }
        public DateTime NgayLap { get; set; }
        public int NhaCungCapID { get; set; }
        public int NhanVienID { get; set; }
        public decimal TongTien { get; set; }
        public string? GhiChu { get; set; }

        public virtual NhaCungCap NhaCungCap { get; set; } = null!;
        public virtual NhanVien NhanVien { get; set; } = null!;
        public virtual ObservableCollectionListSource<HoaDonMua_CT> HoaDonMua_ChiTiet { get; } = new();
    }
}

