using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System.ComponentModel.DataAnnotations;

namespace NotesMvc.Models
{
    public class Note
    {
        [BsonId] public ObjectId _id { get; set; }
        public int Id { get; set; }
        
        [Required(ErrorMessage = "Title is required")]
        [StringLength(100, ErrorMessage = "Title cannot exceed 100 characters")]
        public string Title { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Content is required")]
        [StringLength(2000, ErrorMessage = "Content cannot exceed 2000 characters")]
        public string Content { get; set; } = string.Empty;
        
        public bool IsPinned { get; set; }
        
        [Display(Name = "Category")]
        public string Category { get; set; } = "General";
        
        [Display(Name = "Priority")]
        public NotePriority Priority { get; set; } = NotePriority.Medium;
        
        [Display(Name = "Created Date")]
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        [Display(Name = "Updated Date")]
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        [Display(Name = "Tags")]
        public List<string> Tags { get; set; } = new();
    }
    
    public enum NotePriority
    {
        Low = 1,
        Medium = 2,
        High = 3,
        Urgent = 4
    }
}
