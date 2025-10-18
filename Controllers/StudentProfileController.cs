using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolProjectMangmentSystemm.Dto;
using SchoolProjectMangmentSystemm.Interface;
using SchoolProjectMangmentSystemm.models;

namespace SchoolProjectMangmentSystemm.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentProfileController : ControllerBase
    {
        private readonly IStudentProfile _db;
        public StudentProfileController(IStudentProfile db)
        {
            _db = db;

        }
        [HttpPost]
        public async Task<IActionResult> AddanewStudentProfile(StudentProfileDto dto)
        {
            if(dto==null)
            {
                return BadRequest();
            }
            StudentProfile s = new StudentProfile {
            Address = dto.Address,
            DateOfBirth = dto.DateOfBirth,
            StudentId=dto.StudentId,
            
            
            };
            
            await _db.Add(s);
            return Ok(dto);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProfiles()
        {
            var r = await _db.GetAllProfilesWithstudent();
            var rr = r.Select(x=>new GetProfileDto
            {
                Address = x.Address,
                DateOfBirth = x.DateOfBirth,
                Student = new StudentDto
                {
                    Email=x.Student.Email,
                    Name=x.Student.Name,
                    Phone=x.Student.Phone
                }
            }).ToList();    
            return Ok(rr);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetAsingleProfile(int id)
        {
            var r = await _db.Getsingleprofile(id);
            var rr = new GetProfileDto
            {
                Address= r.Address,
                DateOfBirth= r.DateOfBirth,
                 Student=new StudentDto
                 {
                     Email =r.Student.Email,
                     Name=r.Student.Name,
                     Phone=r.Student.Phone
                 }
            };
            return Ok(rr);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, StudentProfileDto dto) 
        {
            var r = await _db.GetById(id);
            if(r==null)
            {
                return NotFound();
            }
            r.DateOfBirth = dto.DateOfBirth;
            r.Address= dto.Address;
           await _db.update(r);
            return Ok(dto);
        
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProfile(int id) 
        {
         await _db.Remove(id);
            return Ok("Deleted");
        
        }
    }

}
