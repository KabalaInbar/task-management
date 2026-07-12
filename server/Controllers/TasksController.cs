using Microsoft.AspNetCore.Mvc;
using server.Models;
using System.Text.Json;

namespace server.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly string _filePath;
    private readonly ILogger<TasksController> _logger;
    private static readonly object _lock = new object();

    private static readonly HashSet<string> ValidPriorities = new() { "נמוכה", "בינונית", "גבוהה" };
    private static readonly HashSet<string> ValidStatuses = new() { "ממתינה", "בתהליך", "הושלמה" };

    public TasksController(ILogger<TasksController> logger)
    {
        _logger = logger;
        _filePath = Path.Combine(Directory.GetCurrentDirectory(), "tasks.json");
        
        // Create empty file if doesn't exist
        if (!System.IO.File.Exists(_filePath))
        {
            System.IO.File.WriteAllText(_filePath, "[]");
        }
    }

    private List<server.Models.Task> ReadTasks()
    {
        lock (_lock)
        {
            var json = System.IO.File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<server.Models.Task>>(json) ?? new List<server.Models.Task>();
        }
    }

    private void WriteTasks(List<server.Models.Task> tasks)
    {
        lock (_lock)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(tasks, options);
            System.IO.File.WriteAllText(_filePath, json);
        }
    }

    [HttpGet]
    public ActionResult<IEnumerable<server.Models.Task>> GetAll()
    {
        try
        {
            var tasks = ReadTasks().OrderByDescending(t => t.CreatedAt).ToList();
            return Ok(tasks);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve tasks");
            return StatusCode(500, new { error = "Failed to retrieve tasks", code = "SERVER_ERROR" });
        }
    }

    [HttpGet("{id}")]
    public ActionResult<server.Models.Task> GetById(string id)
    {
        if (string.IsNullOrEmpty(id))
        {
            return BadRequest(new { error = "Invalid task id", code = "VALIDATION_ERROR" });
        }

        try
        {
            var tasks = ReadTasks();
            var task = tasks.FirstOrDefault(t => t.Id == id);
            return task is null ? NotFound() : Ok(task);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve task {TaskId}", id);
            return StatusCode(500, new { error = "Failed to retrieve task", code = "SERVER_ERROR" });
        }
    }

    [HttpPost]
    public ActionResult<server.Models.Task> Create([FromBody] server.Models.Task task)
    {
        // Validation
        if (string.IsNullOrWhiteSpace(task.Title))
        {
            return BadRequest(new { error = "Title is required", code = "VALIDATION_ERROR" });
        }

        if (task.Title.Length > 200)
        {
            return BadRequest(new { error = "Title must be less than 200 characters", code = "VALIDATION_ERROR" });
        }

        if (!ValidPriorities.Contains(task.Priority))
        {
            return BadRequest(new { error = "Invalid priority. Must be: Low, Medium, or High", code = "VALIDATION_ERROR" });
        }

        if (!ValidStatuses.Contains(task.Status))
        {
            return BadRequest(new { error = "Invalid status. Must be: Waiting, In Progress, or Completed", code = "VALIDATION_ERROR" });
        }

        if (task.DueDate == default)
        {
            return BadRequest(new { error = "Due date is required", code = "VALIDATION_ERROR" });
        }

        task.Id = Guid.NewGuid().ToString();
        task.CreatedAt = DateTime.UtcNow;
        task.UpdatedAt = DateTime.UtcNow;

        try
        {
            var tasks = ReadTasks();
            tasks.Add(task);
            WriteTasks(tasks);
            return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create task");
            return StatusCode(500, new { error = "Failed to create task", code = "SERVER_ERROR" });
        }
    }

    [HttpPut("{id}")]
    public ActionResult<server.Models.Task> Update(string id, [FromBody] server.Models.Task task)
    {
        if (string.IsNullOrEmpty(id))
        {
            return BadRequest(new { error = "Invalid task id", code = "VALIDATION_ERROR" });
        }

        // Validation
        if (string.IsNullOrWhiteSpace(task.Title))
        {
            return BadRequest(new { error = "Title is required", code = "VALIDATION_ERROR" });
        }

        if (task.Title.Length > 200)
        {
            return BadRequest(new { error = "Title must be less than 200 characters", code = "VALIDATION_ERROR" });
        }

        if (!ValidPriorities.Contains(task.Priority))
        {
            return BadRequest(new { error = "Invalid priority. Must be: Low, Medium, or High", code = "VALIDATION_ERROR" });
        }

        if (!ValidStatuses.Contains(task.Status))
        {
            return BadRequest(new { error = "Invalid status. Must be: Waiting, In Progress, or Completed", code = "VALIDATION_ERROR" });
        }

        if (task.DueDate == default)
        {
            return BadRequest(new { error = "Due date is required", code = "VALIDATION_ERROR" });
        }

        try
        {
            var tasks = ReadTasks();
            var existing = tasks.FirstOrDefault(t => t.Id == id);
            if (existing is null)
            {
                return NotFound();
            }

            task.Id = id;
            task.CreatedAt = existing.CreatedAt;
            task.UpdatedAt = DateTime.UtcNow;

            var index = tasks.IndexOf(existing);
            tasks[index] = task;
            WriteTasks(tasks);
            return Ok(task);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update task {TaskId}", id);
            return StatusCode(500, new { error = "Failed to update task", code = "SERVER_ERROR" });
        }
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(string id)
    {
        if (string.IsNullOrEmpty(id))
        {
            return BadRequest(new { error = "Invalid task id", code = "VALIDATION_ERROR" });
        }

        try
        {
            var tasks = ReadTasks();
            var task = tasks.FirstOrDefault(t => t.Id == id);
            if (task is null)
            {
                return NotFound();
            }

            tasks.Remove(task);
            WriteTasks(tasks);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete task {TaskId}", id);
            return StatusCode(500, new { error = "Failed to delete task", code = "SERVER_ERROR" });
        }
    }
}
