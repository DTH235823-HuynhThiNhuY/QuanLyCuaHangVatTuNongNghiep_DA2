using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHangVatTuNongNghiep.Data
{
    public class LoaiSanPham
    {
        [Key]
        public int ID { get; set; }
        [Required, MaxLength(150)]
        public string TenLoai { get; set; } = null!;
        [MaxLength(250)]
        public string? MoTa { get; set; }
        public virtual ObservableCollectionListSource<SanPham> SanPhams { get; } = new();
    }
}
