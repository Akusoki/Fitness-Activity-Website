using Microsoft.AspNetCore.Mvc;
using StravaAdminAPIv2.Models;

namespace StravaAdminAPIv2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly ILogger<CoursesController> _logger;

        public CoursesController(ILogger<CoursesController> logger)
        {
            _logger = logger;
        }

        // Sample data - replace with database calls later
        private static List<Course> Courses = new List<Course>
        {
            new Course
            {
                Id = "PE101",
                Name = "Fitness Fundamentals",
                Enrolled = 45,
                ActivityTypes = new List<string> { "Run", "Walk" },
                Requirements = "30 mins x 3/week",
                Semester = "Fall 2025",
                Department = "Physical Education",
                SyncRate = 96
            },
            new Course
            {
                Id = "PE205",
                Name = "Advanced Conditioning",
                Enrolled = 28,
                ActivityTypes = new List<string> { "Run", "Bike", "Swim" },
                Requirements = "45 mins x 4/week",
                Semester = "Fall 2025",
                Department = "Physical Education",
                SyncRate = 92
            },
            new Course
            {
                Id = "WELL110",
                Name = "Wellness & Activity",
                Enrolled = 32,
                ActivityTypes = new List<string> { "Run", "Walk", "Bike" },
                Requirements = "30 mins x 3/week",
                Semester = "Fall 2025",
                Department = "Health Sciences",
                SyncRate = 88
            }
        };

        // GET: api/courses
        [HttpGet]
        public ActionResult<IEnumerable<Course>> GetAllCourses()
        {
            return Ok(Courses);
        }

        // GET: api/courses/PE101
        [HttpGet("{id}")]
        public ActionResult<Course> GetCourse(string id)
        {
            var course = Courses.FirstOrDefault(c => c.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
            if (course == null)
                return NotFound();
            return Ok(course);
        }

        // POST: api/courses
        [HttpPost]
        public ActionResult<Course> CreateCourse([FromBody] Course course)
        {
            // Check if course ID already exists
            if (Courses.Any(c => c.Id.Equals(course.Id, StringComparison.OrdinalIgnoreCase)))
            {
                return Conflict(new { message = $"Course with ID '{course.Id}' already exists" });
            }

            Courses.Add(course);
            return CreatedAtAction(nameof(GetCourse), new { id = course.Id }, course);
        }

        // PUT: api/courses/PE101
        [HttpPut("{id}")]
        public IActionResult UpdateCourse(string id, [FromBody] Course updatedCourse)
        {
            var course = Courses.FirstOrDefault(c => c.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
            if (course == null)
                return NotFound();

            course.Name = updatedCourse.Name;
            course.Enrolled = updatedCourse.Enrolled;
            course.ActivityTypes = updatedCourse.ActivityTypes;
            course.Requirements = updatedCourse.Requirements;
            course.Semester = updatedCourse.Semester;
            course.Department = updatedCourse.Department;
            course.SyncRate = updatedCourse.SyncRate;

            return NoContent();
        }

        // DELETE: api/courses/PE101
        [HttpDelete("{id}")]
        public IActionResult DeleteCourse(string id)
        {
            var course = Courses.FirstOrDefault(c => c.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
            if (course == null)
                return NotFound();

            Courses.Remove(course);
            return NoContent();
        }

        // GET: api/courses/stats
        [HttpGet("stats")]
        public ActionResult<object> GetCourseStats()
        {
            var stats = new
            {
                ActiveCourses = Courses.Count,
                TotalEnrolled = Courses.Sum(c => c.Enrolled),
                AverageSyncRate = Courses.Count > 0 ? Math.Round(Courses.Average(c => c.SyncRate), 1) : 0
            };
            return Ok(stats);
        }

        // GET: api/courses/by-department/Physical%20Education
        [HttpGet("by-department/{department}")]
        public ActionResult<IEnumerable<Course>> GetCoursesByDepartment(string department)
        {
            var filteredCourses = Courses.Where(c => c.Department.Equals(department, StringComparison.OrdinalIgnoreCase));
            return Ok(filteredCourses);
        }

        // GET: api/courses/by-semester/Fall%202025
        [HttpGet("by-semester/{semester}")]
        public ActionResult<IEnumerable<Course>> GetCoursesBySemester(string semester)
        {
            var filteredCourses = Courses.Where(c => c.Semester.Equals(semester, StringComparison.OrdinalIgnoreCase));
            return Ok(filteredCourses);
        }

        // POST: api/courses/PE101/export
        [HttpPost("{id}/export")]
        public ActionResult ExportCourse(string id)
        {
            var course = Courses.FirstOrDefault(c => c.Id.Equals(id, StringComparison.OrdinalIgnoreCase));
            if (course == null)
                return NotFound();

            // In a real implementation, this would generate a CSV/Excel file
            return Ok(new { message = $"Course {id} export initiated", course });
        }
    }
}
