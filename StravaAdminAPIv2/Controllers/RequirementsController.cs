using Microsoft.AspNetCore.Mvc;
using StravaAdminAPIv2.Models;

namespace StravaAdminAPIv2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RequirementsController : ControllerBase
    {
        private readonly ILogger<RequirementsController> _logger;

        public RequirementsController(ILogger<RequirementsController> logger)
        {
            _logger = logger;
        }

        // Sample data - replace with database calls later
        private static List<Requirement> Requirements = new List<Requirement>
        {
            new Requirement
            {
                Id = "PE101",
                Course = "Fitness Fundamentals",
                Weekly = new WeeklyRequirement
                {
                    Frequency = 3,
                    Duration = 30,
                    Intensity = "Moderate"
                },
                Activities = new List<string> { "Run", "Walk" },
                Verification = new VerificationSettings
                {
                    Gps = true,
                    HeartRate = false,
                    Photo = false
                },
                Grading = new GradingBreakdown
                {
                    Completion = 70,
                    Intensity = 15,
                    Consistency = 15
                }
            },
            new Requirement
            {
                Id = "PE205",
                Course = "Advanced Conditioning",
                Weekly = new WeeklyRequirement
                {
                    Frequency = 4,
                    Duration = 45,
                    Intensity = "High"
                },
                Activities = new List<string> { "Run", "Bike", "Swim" },
                Verification = new VerificationSettings
                {
                    Gps = true,
                    HeartRate = true,
                    Photo = false
                },
                Grading = new GradingBreakdown
                {
                    Completion = 60,
                    Intensity = 25,
                    Consistency = 15
                }
            }
        };

        // GET: api/requirements
        [HttpGet]
        public ActionResult<IEnumerable<Requirement>> GetAllRequirements()
        {
            return Ok(Requirements);
        }

        // GET: api/requirements/PE101
        [HttpGet("{id}")]
        public ActionResult<Requirement> GetRequirement(string id)
        {
            var requirement = Requirements.FirstOrDefault(r => r.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
            if (requirement == null)
                return NotFound();
            return Ok(requirement);
        }

        // POST: api/requirements
        [HttpPost]
        public ActionResult<Requirement> CreateRequirement([FromBody] Requirement requirement)
        {
            // Check if requirement for this course already exists
            if (Requirements.Any(r => r.Id.Equals(requirement.Id, StringComparison.OrdinalIgnoreCase)))
            {
                return Conflict(new { message = $"Requirement for course '{requirement.Id}' already exists" });
            }

            // Validate grading breakdown totals 100%
            var gradingTotal = requirement.Grading.Completion + requirement.Grading.Intensity + requirement.Grading.Consistency;
            if (gradingTotal != 100)
            {
                return BadRequest(new { message = $"Grading breakdown must total 100% (current: {gradingTotal}%)" });
            }

            Requirements.Add(requirement);
            return CreatedAtAction(nameof(GetRequirement), new { id = requirement.Id }, requirement);
        }

        // PUT: api/requirements/PE101
        [HttpPut("{id}")]
        public IActionResult UpdateRequirement(string id, [FromBody] Requirement updatedRequirement)
        {
            var requirement = Requirements.FirstOrDefault(r => r.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
            if (requirement == null)
                return NotFound();

            // Validate grading breakdown totals 100%
            var gradingTotal = updatedRequirement.Grading.Completion + updatedRequirement.Grading.Intensity + updatedRequirement.Grading.Consistency;
            if (gradingTotal != 100)
            {
                return BadRequest(new { message = $"Grading breakdown must total 100% (current: {gradingTotal}%)" });
            }

            requirement.Course = updatedRequirement.Course;
            requirement.Weekly = updatedRequirement.Weekly;
            requirement.Activities = updatedRequirement.Activities;
            requirement.Verification = updatedRequirement.Verification;
            requirement.Grading = updatedRequirement.Grading;

            return NoContent();
        }

        // DELETE: api/requirements/PE101
        [HttpDelete("{id}")]
        public IActionResult DeleteRequirement(string id)
        {
            var requirement = Requirements.FirstOrDefault(r => r.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
            if (requirement == null)
                return NotFound();

            Requirements.Remove(requirement);
            return NoContent();
        }

        // POST: api/requirements/PE101/clone
        [HttpPost("{id}/clone")]
        public ActionResult<Requirement> CloneRequirement(string id, [FromQuery] string newId)
        {
            var requirement = Requirements.FirstOrDefault(r => r.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
            if (requirement == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(newId))
            {
                return BadRequest(new { message = "New course ID is required for cloning" });
            }

            if (Requirements.Any(r => r.Id.Equals(newId, StringComparison.OrdinalIgnoreCase)))
            {
                return Conflict(new { message = $"Requirement for course '{newId}' already exists" });
            }

            var clonedRequirement = new Requirement
            {
                Id = newId,
                Course = $"Copy of {requirement.Course}",
                Weekly = new WeeklyRequirement
                {
                    Frequency = requirement.Weekly.Frequency,
                    Duration = requirement.Weekly.Duration,
                    Intensity = requirement.Weekly.Intensity
                },
                Activities = new List<string>(requirement.Activities),
                Verification = new VerificationSettings
                {
                    Gps = requirement.Verification.Gps,
                    HeartRate = requirement.Verification.HeartRate,
                    Photo = requirement.Verification.Photo
                },
                Grading = new GradingBreakdown
                {
                    Completion = requirement.Grading.Completion,
                    Intensity = requirement.Grading.Intensity,
                    Consistency = requirement.Grading.Consistency
                }
            };

            Requirements.Add(clonedRequirement);
            return CreatedAtAction(nameof(GetRequirement), new { id = clonedRequirement.Id }, clonedRequirement);
        }

        // GET: api/requirements/export
        [HttpGet("export")]
        public ActionResult ExportAllRequirements()
        {
            // In a real implementation, this would generate a CSV/JSON file for download
            return Ok(new { message = "Export initiated", data = Requirements });
        }

        // POST: api/requirements/import
        [HttpPost("import")]
        public ActionResult ImportRequirements([FromBody] List<Requirement> importedRequirements)
        {
            if (importedRequirements == null || !importedRequirements.Any())
            {
                return BadRequest(new { message = "No requirements provided for import" });
            }

            int added = 0;
            int skipped = 0;

            foreach (var req in importedRequirements)
            {
                if (!Requirements.Any(r => r.Id.Equals(req.Id, StringComparison.OrdinalIgnoreCase)))
                {
                    Requirements.Add(req);
                    added++;
                }
                else
                {
                    skipped++;
                }
            }

            return Ok(new { message = $"Import complete: {added} added, {skipped} skipped (already exist)" });
        }
    }
}
