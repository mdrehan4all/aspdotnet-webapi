using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace WebApplication22_webapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        public readonly ApidemoContext context;

        public StudentController(ApidemoContext context)
        {
            this.context = context;
        }

        [HttpGet]
        public async Task<ActionResult<List<Student>>> Get()
        {
            var student = await context.Students.ToListAsync();
            return student;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> Get(int id)
        {
            var student = await context.Students.FirstOrDefaultAsync(item => item.Roll == id);
            if(student != null)
            {
                return student;
            }
            return NotFound();
        }

        [HttpPost]
        public async Task<ActionResult> Create(Student stu)
        {
            if(stu != null)
            {
                context.Students.Add(stu);
                await context.SaveChangesAsync();
                return Ok();
            }
            return NotFound();
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, Student stu)
        {
            if (id == stu.Roll)
            {
                // context.Entry(stu).State = EntityState.Modified;
                context.Students.Update(stu);
                await context.SaveChangesAsync();
                return Ok();
            }
            return NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int? id)
        {
            if(id != null)
            {
                var stu = await context.Students.FirstOrDefaultAsync(item => item.Roll == id);
                if(stu != null)
                {
                    context.Students.Remove(stu);
                    await context.SaveChangesAsync();
                    return Ok();
                }
            }
            return NotFound();
        }
    }
}
