
using Microsoft.AspNetCore.Mvc;
using FixIt.Module6.Models;

namespace FixIt.Module6.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ServicesController : ControllerBase
    {
        // In-memory service storage
        private static readonly List<Service> services = new()
        {
            new Service
            {
                Id = 1,
                Name = "AC Repair",
                Category = "Home Appliances"
            },
            new Service
            {
                Id = 2,
                Name = "TV Repair",
                Category = "Electronics"
            },
            new Service
            {
                Id = 3,
                Name = "Pipe Leakage Repair",
                Category = "Plumbing"
            },
            new Service
            {
                Id = 4,
                Name = "Wiring Repair",
                Category = "Electrical"
            },
            new Service
            {
                Id = 5,
                Name = "Bike Servicing",
                Category = "Vehicle Repair"
            }
        };

        // GET: api/services
        [HttpGet]
        public ActionResult<List<Service>> GetAllServices()
        {
            return Ok(services);
        }

        // GET: api/services/1
        [HttpGet("{id}")]
        public ActionResult<Service> GetServiceById(int id)
        {
            var service = services.Find(s => s.Id == id);

            if (service == null)
            {
                return NotFound(new
                {
                    Message = "Service not found",
                    ServiceId = id
                });
            }

            return Ok(service);
        }

        // POST: api/services
        [HttpPost]
        public ActionResult<Service> AddService(Service service)
        {
            if (services.Any(s => s.Id == service.Id))
            {
                return Conflict(new
                {
                    Message = "Service ID already exists"
                });
            }

            if (service.Id <= 0)
            {
                return BadRequest(new
                {
                    Message = "Service ID must be positive"
                });
            }

            services.Add(service);

            return CreatedAtAction(
                nameof(GetServiceById),
                new { id = service.Id },
                service
            );
        }

        // DELETE: api/services/1
        [HttpDelete("{id}")]
        public IActionResult DeleteService(int id)
        {
            var service = services.Find(s => s.Id == id);

            if (service == null)
            {
                return NotFound(new
                {
                    Message = "Service not found",
                    ServiceId = id
                });
            }

            services.Remove(service);

            return Ok(new
            {
                Message = "Service deleted successfully",
                ServiceId = id
            });
        }
    }
}
