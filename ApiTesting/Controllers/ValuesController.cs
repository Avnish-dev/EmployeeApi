
using ApiTesting.Model;
using Microsoft.AspNetCore.Mvc;

namespace ApiTesting.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        private readonly Logic logic;

        public ValuesController(Logic logic)
        {
            this.logic = logic;
        }

        // GET: api/Values
        [HttpGet]
        public IActionResult ListofEmp()
        {
            var data = logic.ListofEmp();
            return Ok(data);
        }

        // GET: api/Values/5
        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var data = logic.ListofEmp()
                            .FirstOrDefault(x => x.Id == id);

            if (data == null)
            {
                return NotFound("Employee not found");
            }

            return Ok(data);
        }

        // POST: api/Values
        [HttpPost]
        public IActionResult insert([FromBody] EmpModel empModel)
        {
            logic.insert(empModel);

            return Ok("Employee inserted successfully");
        }

        // PUT: api/Values/5
        [HttpPut("{id}")]
        public IActionResult update(int id, [FromBody] EmpModel empModelobj)
        {
            if (id != empModelobj.Id)
            {
                return BadRequest("Employee ID mismatch");
            }

            logic.update(empModelobj);

            return Ok("Employee updated successfully");
        }

        // DELETE: api/Values/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            logic.Delete(id);

            return Ok("Employee deleted successfully");
        }
    }
}
