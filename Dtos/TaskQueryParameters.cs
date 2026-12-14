using TaskFlow.Models;

namespace TaskFlow.Dtos;

public record TaskQueryParameters
{
    public TaskItemStatus? Status { get; set; }
    public string? Search { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int? ProjectId { get; set; }
    public string? SortBy { get; set; }
    public bool SortDescending { get; set; } = false;
}
