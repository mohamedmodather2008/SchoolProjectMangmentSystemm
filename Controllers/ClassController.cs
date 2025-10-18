using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolProjectMangmentSystemm.Dto;
using SchoolProjectMangmentSystemm.Interface;
using SchoolProjectMangmentSystemm.models;

namespace SchoolProjectMangmentSystemm.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClassController : ControllerBase
    {
        private readonly IClass _db;
        public ClassController(IClass db)
        {
            _db = db;
            
        }
        [HttpPost]
        public async Task<IActionResult> AddClasswithateacher(ClassDto dto)
        {
            Class c = new Class
            {
                Capacity=dto.Capacity,
                Grade=dto.Grade,
                Name=dto.Name,
                TeacherId=dto.TeacherId, 
                
            };
            await _db.Add(c);
            return Ok(dto);
        }
        [HttpGet]
        public async Task <IActionResult> GetAllClasswithInfo()
        {
            var r = await _db.GetClassInfo();
            var rr =r.Select(c=>new GetClassInfoDto
            {
                Capacity = c.Capacity,
                Grade = c.Grade,
                Name = c.Name,
                countStudent =c.Students.Count,
                dtos=c.Students.Select(c=>new StudentDto
                {
                    Name = c.Name,  
                    Email = c.Email,
                    Phone=c.Phone,
                }).ToList(),
                Teacher = new TeacherDto
                {
                    Email=c.Teacher.Email,
                    Name=c.Teacher.Name,
                    Specialization=c.Teacher.Specialization,
                } 
                 
            }).OrderByDescending(c=>c.countStudent).ToList();
            return Ok(rr);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateClassandherTeacher(int id,ClassDto dto)
        {
            var r = await _db.Getclasswithstudent(id);
            r.TeacherId=dto.TeacherId;
            r.Name=dto.Name;
             r.Capacity =dto.Capacity;
            r.Grade =dto.Grade;
            if (r.Capacity < r.Students.Count)
            {
                return BadRequest("Cant update capacity");
            }
            await _db.update(r);
            return Ok(dto);
        }
    }
}
