using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolProjectMangmentSystemm.Dto;
using SchoolProjectMangmentSystemm.Interface;
using SchoolProjectMangmentSystemm.models;

namespace SchoolProjectMangmentSystemm.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        private readonly ISubject _db;
        public SubjectController(ISubject subject)
        {
            _db = subject;
            
        }
        [HttpPost]
        public async Task<IActionResult> AddAnewSubject(CreateSubjectDto dto)
        {
            Subject s = new Subject
            {
                Code = dto.Code,
                Description = dto.Description,
                Name = dto.Name,
                Students = dto.dtos.Select(c => new Student
                {
                    Name = c.Name,
                 Email = c.Email,
                 Phone = c.Phone,

                }).ToList()

            };
            await _db.Add(s);
            return Ok(dto);

        }
        [HttpGet]
         public async Task<IActionResult > GetAllSubject(int min)
        {
            var r = await _db.GetAllsubjects(min);
            var rr = r.Select(v => new CreateSubjectDto
            {
                Code = v.Code,
                Description = v.Description,
                Name = v.Name,
                CountStudent =v.Students.Count(),
                dtos = v.Students.Select(c => new StudentDto
                {
                    Name = c.Name,
                    Email = c.Email,
                    Phone = c.Phone,

                }).ToList()
            }).OrderByDescending(c=>c.CountStudent). ToList();
            return Ok(rr);

        }
    }
}
