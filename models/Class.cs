using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolProjectMangmentSystemm.models
{
    public class Class
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Grade { get; set; }

        [Range(1, int.MaxValue)]
        public int Capacity { get; set; }

        public int TeacherId { get; set; }

        [ForeignKey(nameof(TeacherId))]
        public Teacher Teacher { get; set; }

   
        public List<Student>? Students { get; set; } 
    }
}
