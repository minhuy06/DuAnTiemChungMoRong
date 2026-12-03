using System;
using System.Collections.Generic;

namespace WebsiteTCMR.Data.Entities;

public partial class TbLoVacXin
{
    public string SoLoVacXin { get; set; } = null!;

    public string MaVacXin { get; set; } = null!;

    public DateOnly? NgaySanXuat { get; set; }

    public DateOnly Hsd { get; set; }

    public string TrangThai { get; set; } = null!;

    public virtual TbDanhMucVacXin MaVacXinNavigation { get; set; } = null!;

    public virtual ICollection<TbCoSoLoVacXin> TbCoSoLoVacXin { get; set; } = new List<TbCoSoLoVacXin>();
}
