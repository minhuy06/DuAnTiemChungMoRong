namespace WebsiteTCMR.Shared.Constants;

public static class Roles
{
    public const string Admin = "VT_ADMIN";
    public const string LeTan = "VT_LETAN";
    public const string BacSiSangLoc = "VT_BSSANGLOC";
    public const string BacSiTiem = "VT_BSTIEM";
    public const string DieuDuong = "VT_DIEUDUONG";
    public const string CatalogManager = "VT_QUANLYDM";
    public const string PhuHuynh = "VT_PHUHUYNH";

    // Dùng nhanh cho [Authorize(Roles = Roles.AllStaff)] trên cổng nội bộ WebsiteTCMR.Web
    public const string AllStaff = Admin + "," + LeTan + "," + BacSiSangLoc + "," + BacSiTiem + "," + DieuDuong + "," + CatalogManager;
}
