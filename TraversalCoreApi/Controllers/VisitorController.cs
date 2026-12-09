using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TraversalCoreProjeApi.DAL.Context;
using TraversalCoreProjeApi.DAL.Entities;

namespace TraversalCoreApi.Controllers
{
    [EnableCors] //CQRS çağırma
    [Route("api/[controller]")]
    [ApiController]
    public class VisitorController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetEmployees()
        {
            using (Context c = new Context())
            {
                var visitor = c.Visitors.ToList();
                return Ok(visitor);
            }
        }
        [HttpPost]
        public IActionResult AddEmployee(Visitor visitor)
        {
            using (Context c = new Context())
            {
                c.Add(visitor);
                c.SaveChanges();
                return Ok();
            }
        }
        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            using (Context c = new Context())
            {
                var visitor = c.Visitors.Find(id);
                if (visitor == null)
                    return NotFound();
                else
                    return Ok(visitor);
            }
        }
        [HttpDelete("{id}")]
        public IActionResult DeleteEmployee(int id)
        {
            using (Context c = new Context())
            {
                var visitor = c.Visitors.Find(id);
                if (visitor == null)
                    return NotFound();
                else
                {
                    c.Remove(visitor);
                    c.SaveChanges();
                    return Ok();
                }
            }
        }
        [HttpPut]
        public IActionResult UpdateEmployee(Visitor visitor)
        {
            using (Context c = new Context())
            {
                var emp = c.Visitors.Find(visitor.VisitorId);
                if (emp == null)
                    return NotFound();
                else
                {
                    emp.Name = visitor.Name;
                    emp.SurName = visitor.SurName;
                    emp.City = visitor.City;
                    emp.Country = visitor.Country;
                    emp.Mail = visitor.Mail;
                    c.Update(emp);
                    c.SaveChanges();
                    return Ok();
                }
            }
        }
    }
}
