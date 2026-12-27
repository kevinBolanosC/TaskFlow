using System.ComponentModel.DataAnnotations;

namespace TaskFlow_API.DTOs
{
    public class UpdateTaskRequest
    {

        [Required(ErrorMessage = "Task title is required.")]
        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Task description is required.")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 500 characters.")]
        public string Description { get; set; } = string.Empty;

        public bool IsCompleted { get; set; } = false;
    }
}
