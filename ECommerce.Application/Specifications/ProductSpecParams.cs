namespace ECommerce.Application.Specifications;

/// <summary>Query-string options for filtering and paging the product catalog.</summary>
public sealed class ProductSpecParams
{
    private const int MaxPageSize = 50;
    private int _pageIndex = 1;
    private int _pageSize = 6;

    public int PageIndex
    {
        get => _pageIndex;
        set => _pageIndex = Math.Max(1, value);
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = Math.Clamp(value, 1, MaxPageSize);
    }

    public int? BrandId { get; set; }
    public int? TypeId { get; set; }
    public string? Search { get; set; }
    public string Sort { get; set; } = "nameAsc";
}
