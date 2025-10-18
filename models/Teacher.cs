using System.ComponentModel.DataAnnotations;

namespace SchoolProjectMangmentSystemm.models
{
    public class Teacher
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, StringLength(50)]
        public string Specialization { get; set; }

        public List<Class>? Classes { get; set; } 
    }
}
