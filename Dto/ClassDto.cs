using System.ComponentModel.DataAnnotations;

namespace SchoolProjectMangmentSystemm.Dto
{
    public class ClassDto
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Grade { get; set; }

        [Range(1, int.MaxValue)]
        public int Capacity { get; set; }
        public int TeacherId { get; set; }

    }
    public class GetClassInfoDto
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Grade { get; set; }

        [Range(1, int.MaxValue)]
        public int Capacity { get; set; }
        public int countStudent {  get; set; }
        public List<StudentDto> dtos { get; set; }
        public TeacherDto Teacher { get; set; }
    }
}
