using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebAPIParameterBindingDemo.DTOs;
using WebAPIParameterBindingDemo.Model;

namespace WebAPIParameterBindingDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CertController : ControllerBase
    {
        // Mock Database for demo purposes
        private static readonly List<Certification> _certifications = new()
        {
            new Certification { Id = 1, Name = "Azure Fundamentals", Category = "Fundamentals", Fee = 165, AvailableSlots = 150 },
            new Certification { Id = 2, Name = "AWS Certified Cloud Practitioner", Category = "Fundamentals", Fee = 100, AvailableSlots = 45 },
            new Certification { Id = 3, Name = "Azure Solutions Architect Expert", Category = "Architecture", Fee = 150, AvailableSlots = 80 },
            new Certification { Id = 4, Name = "AWS Certified SysOps Administrator – Associate", Category = "Administrator", Fee = 150, AvailableSlots = 200 }
        };

        // 1. DEMO: [FromQuery]
        // Used for filtering, sorting, or pagination. Optional parameters.
        // URL Example: GET /api/cert?category=Fundamentals&minFee=100
        [HttpGet]
        public IActionResult GetCertficates(
            [FromQuery] string? category,
            [FromQuery] decimal? minFee)
        {
            var query = _certifications.AsQueryable();

            if (!string.IsNullOrEmpty(category))
            {
                query = query.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
            }

            if (minFee.HasValue)
            {
                query = query.Where(p => p.Fee >= minFee.Value);
            }

            return Ok(query.ToList());
        }

        // 2. DEMO: [FromRoute]
        // Used when the data is a structural part of the URL path (usually IDs).
        // URL Example: GET /api/cert/3
        [HttpGet("{id:int}")]
        public IActionResult GetCertficateById([FromRoute] int id)
        {
            var cert = _certifications.FirstOrDefault(p => p.Id == id);
            if (cert == null)
            {
                return NotFound(new { Message = $"Certficate with ID {id} not found." });
            }

            return Ok(cert);
        }

        // 3. DEMO: [FromBody]
        // Used to accept complex payloads (JSON data) in the HTTP Request Body.
        // URL Example: POST /api/cert
        [HttpPost]
        public IActionResult CreateCertficate([FromBody] Certification newCertficate)
        {
            if (newCertficate == null)
            {
                return BadRequest("Certficate data cannot be null.");
            }

            // Assign an auto-incremented ID
            newCertficate.Id = _certifications.Max(p => p.Id) + 1;
            _certifications.Add(newCertficate);

            // Returns 201 Created with a link to get the specific item
            return CreatedAtAction(nameof(GetCertficateById), new { id = newCertficate.Id }, newCertficate);
        }

        // 4. DEMO: MIXED SOURCES ([FromRoute] + [FromBody])
        // Common in PUT/PATCH requests where you need the resource identifier from the route
        // and the updated details from the body.
        // URL Example: PATCH /api/cert/2/slot
        [HttpPatch("{id:int}/slot")]
        public IActionResult UpdateStock(
            [FromRoute] int id,
            [FromBody] UpdateQuantity slotDto)
        {
            var cert = _certifications.FirstOrDefault(p => p.Id == id);
            if (cert == null)
            {
                return NotFound(new { Message = $"Certficate with ID {id} not found." });
            }

            // Update the slot property
            cert.AvailableSlots += slotDto.NewQuantity;

            return Ok(new { Message = $"Slot for cert {id} updated successfully.", Certficate = cert });
        }
    }
}
