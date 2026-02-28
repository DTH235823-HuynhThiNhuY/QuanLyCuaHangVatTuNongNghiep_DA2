using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHangVatTuNongNghiep.Data
{
    public class HoaDonMua_CT
    {
        [Key]
        public int ID { get; set; }
        public int HoaDonMuaID { get; set; }
        public int SanPhamID { get; set; }
        public int SoLuong { get; set; }
        public decimal DonGia { get; set; }
        public decimal ThanhTien { get; set; }

        public virtual HoaDonMua HoaDonMua { get; set; } = null!;
        public virtual SanPham SanPham { get; set; } = null!;
    }
}

