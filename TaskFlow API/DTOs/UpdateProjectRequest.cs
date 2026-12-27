using System.ComponentModel.DataAnnotations;

namespace TaskFlow_API.DTOs
{
    public class UpdateProjectRequest
    {
        [Required(ErrorMessage = "Project name is required.")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
        public string Name { get; set; } = string.Empty;
        [Required(ErrorMessage = "Project description is required.")]
        [StringLength(500, ErrorMessage = "Description cannot exceed 100 characters.")]
        public string Description { get; set; } = string.Empty;

        public List<int>? TaskItems { get; set; }
    }
}
