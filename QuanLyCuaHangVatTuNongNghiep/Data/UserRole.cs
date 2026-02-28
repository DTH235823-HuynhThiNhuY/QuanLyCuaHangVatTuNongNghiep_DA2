using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyCuaHangVatTuNongNghiep.Data
{
    public class UserRole
    {
        public int UserID { get; set; }
        public int RoleID { get; set; }

        public User User { get; set; } = null!;
        public Role Role { get; set; } = null!;
    }
}
