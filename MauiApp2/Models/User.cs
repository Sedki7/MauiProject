namespace MauiApp2.Models
{
    public class User
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public List<Project> Projects { get; set; } = new();

        public override string ToString()
        {
            return $"User{{id={Id}, name='{Name}', email='{Email}', imageUrl='{ImageUrl}', projects={Projects?.Count ?? 0}}}";
        }
    }
}