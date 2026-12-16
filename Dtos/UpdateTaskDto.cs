using System.ComponentModel.DataAnnotations;

namespace TaskFlow.Dtos;

public record UpdateTaskDto(
    string Title,
    string? Description,
    DateTime? Deadline,
    int ProjectId
    );
