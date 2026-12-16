using FluentValidation;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using TaskFlow.Dtos;
using TaskFlow.Interfaces.Services;
using TaskFlow.Validators;

namespace TaskFlow.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TaskItemsController : ControllerBase
{
    private readonly ITaskService _taskService;
    private readonly IValidator<TaskQueryParameters> _queryParamsValidator;
    private readonly IValidator<CreateTaskDto> _createTaskValidator;
    private readonly IValidator<UpdateTaskDto> _updateTaskValidator;

    public TaskItemsController(ITaskService taskService,
        IValidator<TaskQueryParameters> queryParamsValidator,
        IValidator<CreateTaskDto> createTaskValidator,
        IValidator<UpdateTaskDto> updateTaskValidator
        )
    {
        _taskService = taskService;
        _queryParamsValidator = queryParamsValidator;
        _createTaskValidator = createTaskValidator;
        _updateTaskValidator = updateTaskValidator;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResult<ResponseTaskDto>>> GetAll([FromQuery] TaskQueryParameters queryParams)
    {
        var validationResult = await _queryParamsValidator.ValidateAsync(queryParams);
        if (!validationResult.IsValid)
        {
            return ValidationProblem(new ValidationProblemDetails(validationResult.ToDictionary()));
        }

        return await _taskService.GetAllAsync(queryParams);
    }

    [HttpGet("{id}", Name = "GetTaskByIdRoute")]
    public async Task<ActionResult<ResponseTaskDto>> GetById(int id)
    {
        var taskItem = await _taskService.GetByIdAsync(id);
        if (taskItem is null)
        {
            return NotFound();
        }

        return taskItem;
    }

    [HttpPost]
    public async Task<ActionResult<ResponseTaskDto>> Create([FromBody] CreateTaskDto dto)
    {
        var validationResult = await _createTaskValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            return ValidationProblem(new ValidationProblemDetails(validationResult.ToDictionary()));
        }

        var newTask = await _taskService.CreateAsync(dto);

        return CreatedAtRoute("GetTaskByIdRoute", new { id = newTask.Id }, newTask);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskDto dto)
    {
        var validationResult = await _updateTaskValidator.ValidateAsync(dto);
        if (!validationResult.IsValid)
        {
            return ValidationProblem(new ValidationProblemDetails(validationResult.ToDictionary()));
        }

        var isUpdated = await _taskService.UpdateAsync(id, dto);

        if (!isUpdated)
        {
            return NotFound();
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var isDeleted = await _taskService.DeleteAsync(id);

        if (!isDeleted)
        {
            return NotFound();
        }

        return NoContent();
    }
}
