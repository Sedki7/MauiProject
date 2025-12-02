using System.Collections.Generic;

namespace MauiApp2.Models
{
    public class Project
    {
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }

        // Relationship: each project has a creator (user)
        public long CreatorId { get; set; }

        // Contributors (many-to-many)
        public List<User> Contributors { get; set; } = new();
    }
}
