using System.Text.Json.Serialization;

namespace TaskFlow_API.DTOs
{
    public class TaskResponse
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public bool IsCompleted { get; set; }

        public int? ProjectId { get; set; }

        public TaskResponse(int id, string title, string description, bool isCompleted, int? projectId)
        {
            Id = id;
            Title = title;
            Description = description;
            IsCompleted = isCompleted;
            ProjectId = projectId;
        }

        [JsonConstructor]
        public TaskResponse() { }
    }
}
