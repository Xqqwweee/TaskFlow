using TaskFlow.Models;

namespace TaskFlow.Dtos;

public record TaskQueryParameters
{
    private int _page = 1;
    private int _pageSize = 10;

    public TaskItemStatus? Status { get; set; }
    public string? Search { get; set; }
    public int Page
    {
        get => _page;
        set => _page = Math.Max(1, value);
    }

    public int PageSize
    {
        get => _pageSize;
        set => _pageSize = Math.Clamp(value, 1, 50);
    }

    public int? ProjectId { get; set; }
    public string? SortBy { get; set; }
    public bool SortDescending { get; set; } = false;
}
