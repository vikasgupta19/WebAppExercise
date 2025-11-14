using System.ComponentModel.DataAnnotations;

namespace NotesMvc.Models
{
    public enum Priority
    {
        Low,
        Medium,
        High
    }

    public class Note
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        public string Content { get; set; }
        public Priority Priority { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
