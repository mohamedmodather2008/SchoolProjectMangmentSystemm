using System.ComponentModel.DataAnnotations;

namespace SchoolProjectMangmentSystemm.Dto
{
    public class TeacherDto
    {
        [Required]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Required, StringLength(50)]
        public string Specialization { get; set; }
        public List<int>? ClassesId { get; set; }
    }
   
}
