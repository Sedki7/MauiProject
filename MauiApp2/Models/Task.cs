namespace MauiApp2.Models
{
    public class Task
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = "TODO";
        public User AssignedTo { get; set; }  // Single user, not List<User>
        public Project Project { get; set; }
    }
}