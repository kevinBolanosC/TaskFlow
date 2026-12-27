namespace TaskFlow_API.Models
{
    public class Project
    {
        public int ProjectId { get; private set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime CreatedAt { get; private set; } = DateTime.Now;
        public List<TaskItem> TaskItems { get; set; } = new();
        public string? UserId { get; set; }


        public Project(string name, string description, string userId)
        {
            Name = name;
            Description = description;
            UserId = userId;
        }

        private Project() { }
    }
}
