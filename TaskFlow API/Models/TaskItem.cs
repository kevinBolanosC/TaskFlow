
namespace TaskFlow_API.Models
{
    public class TaskItem
    {
        public int Id { get;  private set; }
        public string Title { get;  set; }
        public string Description { get;  set; }
        public bool IsCompleted { get; set; } = false;
        public int? ProjectId { get; private set; }
        public Project? Project { get;  set;}
        public string? UserId { get; set; }
        public TaskItem(string title, string description, bool isCompleted, string userId)
        {
            Title = title;
            Description = description;
            IsCompleted = isCompleted;
            UserId = userId;
        }

        public TaskItem(int id,string title, string description, bool isCompleted, string userId)
        {
            Id = id;
            Title = title;
            Description = description;
            IsCompleted = isCompleted;
            UserId = userId;
        }
        public void AssignToProject(int projectId)
        {
            if (projectId <= 0)
            {
                throw new ArgumentException("Invalid project ID.");
            }

            ProjectId = projectId;
        }
    }
}
