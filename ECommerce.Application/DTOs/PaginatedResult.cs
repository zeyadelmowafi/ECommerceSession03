namespace ECommerce.Application.DTOs;

/// <summary>Page data plus the total matching record count.</summary>
public sealed record PaginatedResult<T>(int PageIndex, int PageSize, int Count, IReadOnlyList<T> Data)
{
    public int TotalPages => PageSize == 0 ? 0 : (int)Math.Ceiling(Count / (double)PageSize);
}
