using System.Text.Json.Serialization;

namespace TaskFlow_API.DTOs
{
    public class ProjectResponse
    {
            public int ProjectId { get; set; }

            public string Name { get; set; } = string.Empty;

            public string Description { get; set; } = string.Empty;

            public List<TaskResponse> TaskItems { get; set; } = new();

        public ProjectResponse(int projectId, string name, string description, List<TaskResponse> taskItems)
        {
            ProjectId = projectId;
            Name = name;
            Description = description;
            TaskItems = taskItems;
        }

        [JsonConstructor]
        public ProjectResponse() { }
    }
}
