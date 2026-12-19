namespace WebsiteTCMR.Web.Models;

public class PagerViewModel
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public int TotalItems { get; set; }
    public string PageParam { get; set; } = "page";

    public int TotalPages => PageSize <= 0
        ? 0
        : (int)Math.Ceiling(TotalItems / (double)PageSize);

    public static PagerViewModel From(int page, int pageSize, int totalItems, string pageParam = "page") =>
        new()
        {
            Page = page,
            PageSize = pageSize,
            TotalItems = totalItems,
            PageParam = pageParam
        };
}
