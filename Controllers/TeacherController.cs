using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolProjectMangmentSystemm.Dto;
using SchoolProjectMangmentSystemm.Interface;
using SchoolProjectMangmentSystemm.models;

namespace SchoolProjectMangmentSystemm.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherController : ControllerBase
    {
        private readonly ITeacher _db;
        private readonly IClass _class;
        public TeacherController(ITeacher dbb, IClass @class)
        {
            _db = dbb;
            _class = @class;
        }
        [HttpPost]
        public async Task<IActionResult> AddTeacher(TeacherDto dto)
        {
            var classes = await _class.GetAll();
            var ides = classes.Where(c => dto.ClassesId.Contains(c.Id)).ToList();
            Teacher t = new Teacher
            {
                Email = dto.Email,
                Name = dto.Name,
                Specialization = dto.Specialization,
                Classes = ides,
            };
            await _db.Add(t);
            return Ok(dto);


        }
        [HttpGet]
        public async Task<IActionResult> GetAllTeachers()
        {
            var r = await _db.GetAllTeachers();
            var rr = r.Select(c => new
            {
                c.Name,
                c.Specialization,
                c.Email,
                Clases = c.Classes.Select(n => new
                {
                    n.Name,
                    n.Grade,
                    n.Capacity,
                    countStudent = n.Students.Count,
                }).ToList()

            }).ToList();
            return Ok(rr);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteIfNoClasses(int id)
        {
            var r = await _db.GetTeacherWithClass(id);
            if(r==null)
            {
                return NotFound("this id is not found");
            }
            if(r.Classes.Any())
            {
                return BadRequest("this teacher has class");

            }
            await _db.Remove(id);
            return Ok("Teacher Deleted");
        }
    }
}
