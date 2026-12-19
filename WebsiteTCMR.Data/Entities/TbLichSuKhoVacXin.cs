namespace WebsiteTCMR.Data.Entities;

public class TbLichSuKhoVacXin
{
    public long Id { get; set; }
    public string MaLoCoSo { get; set; } = null!;
    public string LoaiGiaoDich { get; set; } = null!;
    public int SoLuong { get; set; }
    public int SoLuongTruoc { get; set; }
    public int SoLuongSau { get; set; }
    public string? LyDo { get; set; }
    public string? NguoiThucHien { get; set; }
    public DateTime ThoiGian { get; set; }
    public virtual TbCoSoLoVacXin MaLoCoSoNavigation { get; set; } = null!;
}
