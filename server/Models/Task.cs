using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace server.Models;

public class Task
{
    [JsonPropertyName("id")]
    public string? Id { get; set; }

    [Required(ErrorMessage = "Title is required")]
    [StringLength(200, ErrorMessage = "Title must be less than 200 characters")]
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Priority is required")]
    [JsonPropertyName("priority")]
    public string Priority { get; set; } = "בינונית";

    [Required(ErrorMessage = "Due date is required")]
    [JsonPropertyName("dueDate")]
    public DateTime DueDate { get; set; }

    [Required(ErrorMessage = "Status is required")]
    [JsonPropertyName("status")]
    public string Status { get; set; } = "ממתינה";

    [JsonPropertyName("createdAt")]
    public DateTime CreatedAt { get; set; }

    [JsonPropertyName("updatedAt")]
    public DateTime UpdatedAt { get; set; }
}
