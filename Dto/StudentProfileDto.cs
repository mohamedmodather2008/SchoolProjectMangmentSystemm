using System.ComponentModel.DataAnnotations;

namespace SchoolProjectMangmentSystemm.Dto
{
    public class StudentProfileDto
    {

        [Required, StringLength(100)]
        public string Address { get; set; }

        public DateTime DateOfBirth { get; set; }
        public int StudentId { get; set; }
    }
    public class GetProfileDto
    {
        [Required, StringLength(100)]
        public string Address { get; set; }

        public DateTime DateOfBirth { get; set; }
        public StudentDto Student { get; set; }
    }
}
