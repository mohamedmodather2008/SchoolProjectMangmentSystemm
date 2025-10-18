using System.ComponentModel.DataAnnotations;

namespace SchoolProjectMangmentSystemm.Dto
{
    public class SubjectDto
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Code { get; set; }

        [StringLength(100)]
        public string? Description { get; set; }

    }
    public class CreateSubjectDto
    {

        [Required]
        public string Name { get; set; }

        [Required]
        public string Code { get; set; }

        [StringLength(100)]
        public string? Description { get; set; }
        public int ?CountStudent {  get; set; }
        public List<StudentDto> dtos { get; set; }
    }
}
