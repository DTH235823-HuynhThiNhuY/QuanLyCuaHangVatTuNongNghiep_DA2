using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHangVatTuNongNghiep.Data
{
    public class SanPhamHetHan
    {
        [Key]
        public int ID { get; set; }
        public int SanPhamID { get; set; }
        public DateTime NgayHetHan { get; set; }
        public string TrangThai { get; set; } = null!;

        public virtual SanPham SanPham { get; set; } = null!;
    }
}
