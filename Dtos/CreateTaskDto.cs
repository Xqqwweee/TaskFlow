
namespace TaskFlow.Dtos;

public record CreateTaskDto(
    string Title,
    string? Description,
    DateTime? Deadline,
    int ProjectId
    );
