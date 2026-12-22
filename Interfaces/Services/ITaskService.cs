using TaskFlow.Dtos;

namespace TaskFlow.Interfaces.Services;

public interface ITaskService
{
    Task<PagedResult<ResponseTaskDto>> GetAllAsync(TaskQueryParameters queryParams);
    Task<ResponseTaskDto> GetByIdAsync(int id);
    Task<ResponseTaskDto> CreateAsync(CreateTaskDto dto);
    Task UpdateAsync(int id, UpdateTaskDto dto);
    Task DeleteAsync(int id);
}
