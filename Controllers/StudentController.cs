using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolProjectMangmentSystemm.Dto;
using SchoolProjectMangmentSystemm.Interface;
using SchoolProjectMangmentSystemm.models;

namespace SchoolProjectMangmentSystemm.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudent _db;
        public StudentController(IStudent db)
        {
            _db = db;
        }
        [HttpPost]
        public async Task<IActionResult> AddStudent(CreateStudenandProfile dto)
        {
            Student s = new Student
            {
                Email = dto.Email,
                Name = dto.Name,
                Phone = dto.Phone,
                StudentProfile = new StudentProfile
                {
                    Address = dto.dto.Address,
                    DateOfBirth = dto.dto.DateOfBirth,
                }

            };
            await _db.Add(s);
            return Ok("Created");



        }
        [HttpGet]
        public async Task<IActionResult> GetStudentDetails()
        {
            var r = await _db.GetAllStudentinclodingDetails();
            var Grade = r.Select(c => c.Class.Grade).ToList();
            var profiles = r.Select(c => c.StudentProfile.DateOfBirth).ToList();
            var rr = r.Select(c => new
            {
                c.Name,
                c.Email,
                c.Phone,
                CountGrade = c.Class.Grade.Count(),
                Subject = c.Subjects.Select(v => new
                {
                    v.Name,
                    v.Description,

                }).ToList(),


            }).ToList();
            rr.GroupBy(c => Grade);
            rr.OrderByDescending(c => profiles);
            return Ok(rr);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIds(int id)
        {
            var r = await _db.GetStudentDetailsById(id);
            if (r == null)
            {
                return NotFound();
            }
            var rr = new
            {
                r.Name,
                r.Email,
                r.Phone,
                r.StudentProfile?.Address,
                r.StudentProfile?.DateOfBirth,
                Class = r.Class == null ? null : new
                {
                    Name = r.Class.Name,
                    Capacity = r.Class.Capacity,
                    Grade = r.Class.Grade,

                },




                Subject = r.Subjects?.Select(v => new
                {
                    v.Name,
                    v.Code,
                    v.Description

                }).ToList(),

            };

            return Ok(rr);

        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, StudentDto dto)
        {
            var r = await _db.GetById(id);
            if (r == null)
            {
                return NotFound();

            }
            r.Name = dto.Name;
            r.Email = dto.Email;
            r.Phone = dto.Phone;

            await _db.update(r);
            return Ok(dto);

        }
    }
}
