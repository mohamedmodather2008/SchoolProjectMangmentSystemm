using System.ComponentModel.DataAnnotations;

namespace SchoolProjectMangmentSystemm.Dto
{
    public class StudentDto
    {

        [Required]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string? Phone { get; set; }
    }
    public class CreateStudenandProfile
    {

        [Required]
        public string Name { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string? Phone { get; set; }
        public StudentProfileDto dto { get; set; }
    }
}
