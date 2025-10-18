using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolProjectMangmentSystemm.models
{
    public class StudentProfile
    {
        [Key]
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Address { get; set; }

        public DateTime DateOfBirth { get; set; }
        public int StudentId { get; set; }
        [ForeignKey("StudentId")]
        public Student? Student {get; set;}
    }
}
