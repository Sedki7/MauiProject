namespace MauiApp2.Models
{
    public class CreateTaskRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = "TODO";
        public long? AssignedToId { get; set; }  // Make it nullable since it's optional
        public long ProjectId { get; set; }      // Required
    }
}