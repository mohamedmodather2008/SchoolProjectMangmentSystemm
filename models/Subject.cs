using System.ComponentModel.DataAnnotations;

namespace SchoolProjectMangmentSystemm.models
{
    public class Subject
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Code { get; set; }

        [StringLength(100)]
        public string? Description { get; set; }

        // Many-to-Many (Student ↔ Subject)
        public List<Student>? Students { get; set; }
    }
}
