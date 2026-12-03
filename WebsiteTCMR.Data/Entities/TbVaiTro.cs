using System;
using System.Collections.Generic;

namespace WebsiteTCMR.Data.Entities;

public partial class TbVaiTro
{
    public string MaVaiTro { get; set; } = null!;

    public string TenVaiTro { get; set; } = null!;

    public string? MoTa { get; set; }

    public string TrangThai { get; set; } = null!;

    public DateTime NgayTao { get; set; }

    public virtual ICollection<TbTaiKhoan> TbTaiKhoan { get; set; } = new List<TbTaiKhoan>();
}
