using Microsoft.AspNetCore.Mvc;
using StravaAdminAPIv2.Models;

namespace StravaAdminAPIv2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly ILogger<UsersController> _logger;

        public UsersController(ILogger<UsersController> logger)
        {
            _logger = logger;
        }

        // Sample data - replace with database calls later
        private static List<User> Users = new List<User>
        {
            new User { Id = 512845, Name = "Ava Thompson", StravaId = "ST12345", Status = "Active", JoinDate = DateTime.Parse("2024-02-14"), Avatar = "https://images.unsplash.com/photo-1544005313-94ddf0286df2?q=80&w=200&auto=format&fit=crop&s=1", Email = "ava.thompson@university.edu", Department = "Physical Education", StravaConnected = true, LastSync = DateTime.Now.AddHours(-2), EnrolledCourses = new List<string> { "PE101", "WELL110" } },
            new User { Id = 498237, Name = "Liam Johnson", StravaId = "ST54321", Status = "Pending", JoinDate = DateTime.Parse("2024-07-12"), Avatar = "https://images.unsplash.com/photo-1545996124-1c3a1b1d5f5b?q=80&w=200&auto=format&fit=crop&s=2", Email = "liam.johnson@university.edu", Department = "Health Sciences", StravaConnected = false, LastSync = null, EnrolledCourses = new List<string> { "PE205" } },
            new User { Id = 527634, Name = "Sophia Lee", StravaId = "ST77777", Status = "Active", JoinDate = DateTime.Parse("2023-11-01"), Avatar = "https://images.unsplash.com/photo-1545996124-1c3a1b1d5f5b?q=80&w=200&auto=format&fit=crop&s=3", Email = "sophia.lee@university.edu", Department = "Physical Education", StravaConnected = true, LastSync = DateTime.Now.AddDays(-1), EnrolledCourses = new List<string> { "PE101" } },
            new User { Id = 503421, Name = "Noah Martinez", StravaId = "ST99999", Status = "Suspended", JoinDate = DateTime.Parse("2022-05-23"), Avatar = "https://images.unsplash.com/photo-1545996124-1c3a1b1d5f5b?q=80&w=200&auto=format&fit=crop&s=4", Email = "noah.martinez@university.edu", Department = "Athletics", StravaConnected = true, LastSync = DateTime.Now.AddDays(-30), EnrolledCourses = new List<string> { "PE205" } },
            new User { Id = 539187, Name = "Olivia Brown", StravaId = "ST22222", Status = "Active", JoinDate = DateTime.Parse("2025-01-02"), Avatar = "https://images.unsplash.com/photo-1545996124-1c3a1b1d5f5b?q=80&w=200&auto=format&fit=crop&s=5", Email = "olivia.brown@university.edu", Department = "Health Sciences", StravaConnected = true, LastSync = DateTime.Now.AddHours(-5), EnrolledCourses = new List<string> { "WELL110" } },
            new User { Id = 491562, Name = "William Davis", StravaId = "ST33333", Status = "Active", JoinDate = DateTime.Parse("2023-03-18"), Avatar = "https://images.unsplash.com/photo-1545996124-1c3a1b1d5f5b?q=80&w=200&auto=format&fit=crop&s=6", Email = "william.davis@university.edu", Department = "Physical Education", StravaConnected = true, LastSync = DateTime.Now.AddHours(-12), EnrolledCourses = new List<string> { "PE101", "PE205" } },
            new User { Id = 524903, Name = "Mia Garcia", StravaId = "ST44444", Status = "Pending", JoinDate = DateTime.Parse("2024-10-01"), Avatar = "https://images.unsplash.com/photo-1545996124-1c3a1b1d5f5b?q=80&w=200&auto=format&fit=crop&s=7", Email = "mia.garcia@university.edu", Department = "Athletics", StravaConnected = false, LastSync = null, EnrolledCourses = new List<string> { "PE101" } },
            new User { Id = 508776, Name = "James Wilson", StravaId = "ST88888", Status = "Active", JoinDate = DateTime.Parse("2021-08-09"), Avatar = "https://images.unsplash.com/photo-1545996124-1c3a1b1d5f5b?q=80&w=200&auto=format&fit=crop&s=8", Email = "james.wilson@university.edu", Department = "Physical Education", StravaConnected = true, LastSync = DateTime.Now.AddDays(-2), EnrolledCourses = new List<string> { "PE205", "WELL110" } }
        };

        // Sample activity data for charts
        private static List<UserActivity> Activities = new List<UserActivity>
        {
            // Ava Thompson's activities
            new UserActivity { UserId = 512845, Date = DateTime.Now.AddDays(-6), DistanceKm = 5.2, DurationMinutes = 32, ActivityType = "Run" },
            new UserActivity { UserId = 512845, Date = DateTime.Now.AddDays(-5), DistanceKm = 3.8, DurationMinutes = 45, ActivityType = "Walk" },
            new UserActivity { UserId = 512845, Date = DateTime.Now.AddDays(-4), DistanceKm = 7.1, DurationMinutes = 38, ActivityType = "Run" },
            new UserActivity { UserId = 512845, Date = DateTime.Now.AddDays(-3), DistanceKm = 4.5, DurationMinutes = 28, ActivityType = "Run" },
            new UserActivity { UserId = 512845, Date = DateTime.Now.AddDays(-2), DistanceKm = 6.3, DurationMinutes = 35, ActivityType = "Run" },
            new UserActivity { UserId = 512845, Date = DateTime.Now.AddDays(-1), DistanceKm = 2.1, DurationMinutes = 25, ActivityType = "Walk" },
            new UserActivity { UserId = 512845, Date = DateTime.Now, DistanceKm = 8.0, DurationMinutes = 42, ActivityType = "Run" },
            // Add some activities for other users
            new UserActivity { UserId = 527634, Date = DateTime.Now.AddDays(-2), DistanceKm = 4.2, DurationMinutes = 30, ActivityType = "Run" },
            new UserActivity { UserId = 539187, Date = DateTime.Now.AddDays(-1), DistanceKm = 15.5, DurationMinutes = 55, ActivityType = "Bike" },
            new UserActivity { UserId = 491562, Date = DateTime.Now, DistanceKm = 6.8, DurationMinutes = 40, ActivityType = "Run" }
        };

        // GET: api/users
        [HttpGet]
        public ActionResult<IEnumerable<User>> GetAllUsers()
        {
            return Ok(Users);
        }

        // GET: api/users/101
        [HttpGet("{id}")]
        public ActionResult<User> GetUser(int id)
        {
            var user = Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound();
            return Ok(user);
        }

        // POST: api/users
        [HttpPost]
        public ActionResult<User> CreateUser([FromBody] User user)
        {
            user.Id = Users.Count > 0 ? Users.Max(u => u.Id) + 1 : 490000;
            user.JoinDate = user.JoinDate == default ? DateTime.Now : user.JoinDate;
            Users.Add(user);
            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, user);
        }

        // PUT: api/users/101
        [HttpPut("{id}")]
        public IActionResult UpdateUser(int id, [FromBody] User updatedUser)
        {
            var user = Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound();

            user.Name = updatedUser.Name;
            user.StravaId = updatedUser.StravaId;
            user.Status = updatedUser.Status;
            user.JoinDate = updatedUser.JoinDate;
            user.Avatar = updatedUser.Avatar;
            user.Email = updatedUser.Email;
            user.Department = updatedUser.Department;
            user.StravaConnected = updatedUser.StravaConnected;
            user.LastSync = updatedUser.LastSync;
            user.EnrolledCourses = updatedUser.EnrolledCourses;

            return NoContent();
        }

        // DELETE: api/users/101
        [HttpDelete("{id}")]
        public IActionResult DeleteUser(int id)
        {
            var user = Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound();

            Users.Remove(user);
            return NoContent();
        }

        // GET: api/users/stats
        [HttpGet("stats")]
        public ActionResult<UserStats> GetUserStats()
        {
            var stats = new UserStats
            {
                TotalUsers = Users.Count,
                ActiveUsers = Users.Count(u => u.Status == "Active"),
                PendingUsers = Users.Count(u => u.Status == "Pending"),
                SuspendedUsers = Users.Count(u => u.Status == "Suspended"),
                ConnectedToStrava = Users.Count(u => u.StravaConnected)
            };
            return Ok(stats);
        }

        // GET: api/users/by-status/Active
        [HttpGet("by-status/{status}")]
        public ActionResult<IEnumerable<User>> GetUsersByStatus(string status)
        {
            var filteredUsers = Users.Where(u => u.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
            return Ok(filteredUsers);
        }

        // GET: api/users/by-department/Physical%20Education
        [HttpGet("by-department/{department}")]
        public ActionResult<IEnumerable<User>> GetUsersByDepartment(string department)
        {
            var filteredUsers = Users.Where(u => u.Department != null && u.Department.Equals(department, StringComparison.OrdinalIgnoreCase));
            return Ok(filteredUsers);
        }

        // GET: api/users/search?q=ava
        [HttpGet("search")]
        public ActionResult<IEnumerable<User>> SearchUsers([FromQuery] string q)
        {
            if (string.IsNullOrWhiteSpace(q))
                return Ok(Users);

            var searchTerm = q.ToLower();
            var results = Users.Where(u =>
                u.Name.ToLower().Contains(searchTerm) ||
                u.StravaId.ToLower().Contains(searchTerm) ||
                u.Id.ToString().Contains(searchTerm) ||
                (u.Email != null && u.Email.ToLower().Contains(searchTerm))
            );
            return Ok(results);
        }

        // GET: api/users/101/activities
        [HttpGet("{id}/activities")]
        public ActionResult<IEnumerable<UserActivity>> GetUserActivities(int id, [FromQuery] int days = 7)
        {
            var user = Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound();

            var cutoffDate = DateTime.Now.AddDays(-days);
            var activities = Activities.Where(a => a.UserId == id && a.Date >= cutoffDate)
                                       .OrderBy(a => a.Date);
            return Ok(activities);
        }

        // POST: api/users/101/pull-data
        [HttpPost("{id}/pull-data")]
        public ActionResult PullUserData(int id)
        {
            var user = Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound();

            if (!user.StravaConnected)
            {
                return BadRequest(new { message = "User has not connected their Strava account" });
            }

            // In a real implementation, this would trigger a Strava API call
            user.LastSync = DateTime.Now;
            return Ok(new { message = $"Data pull initiated for user {user.Name}", lastSync = user.LastSync });
        }

        // POST: api/users/bulk-pull
        [HttpPost("bulk-pull")]
        public ActionResult BulkPullData()
        {
            var connectedUsers = Users.Where(u => u.StravaConnected).ToList();
            foreach (var user in connectedUsers)
            {
                user.LastSync = DateTime.Now;
            }

            return Ok(new { message = $"Bulk data pull initiated for {connectedUsers.Count} users" });
        }

        // POST: api/users/101/send-instructions
        [HttpPost("{id}/send-instructions")]
        public ActionResult SendConnectionInstructions(int id)
        {
            var user = Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound();

            // In a real implementation, this would send an email with Strava connection instructions
            return Ok(new { message = $"Connection instructions sent to {user.Email ?? user.Name}" });
        }

        // POST: api/users/101/update-status
        [HttpPost("{id}/update-status")]
        public ActionResult UpdateUserStatus(int id, [FromBody] StatusUpdateRequest request)
        {
            var user = Users.FirstOrDefault(u => u.Id == id);
            if (user == null)
                return NotFound();

            var validStatuses = new[] { "Active", "Pending", "Suspended" };
            if (!validStatuses.Contains(request.Status, StringComparer.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = $"Invalid status. Must be one of: {string.Join(", ", validStatuses)}" });
            }

            user.Status = request.Status;
            return Ok(new { message = $"User status updated to {request.Status}", user });
        }

        // GET: api/users/export
        [HttpGet("export")]
        public ActionResult ExportUsers()
        {
            // In a real implementation, this would generate a CSV file
            var exportData = Users.Select(u => new
            {
                u.Id,
                u.Name,
                u.StravaId,
                u.Status,
                JoinDate = u.JoinDate.ToString("yyyy-MM-dd"),
                u.Email,
                u.Department,
                u.StravaConnected,
                LastSync = u.LastSync?.ToString("yyyy-MM-dd HH:mm") ?? "Never",
                Courses = u.EnrolledCourses != null ? string.Join(", ", u.EnrolledCourses) : ""
            });
            return Ok(new { message = "Export generated", data = exportData });
        }

        // GET: api/users/export-strava-ids
        [HttpGet("export-strava-ids")]
        public ActionResult ExportStravaIds()
        {
            var stravaIds = Users
                .Where(u => u.StravaConnected && !string.IsNullOrEmpty(u.StravaId))
                .Select(u => new { u.Id, u.Name, u.StravaId });
            return Ok(new { message = "Strava IDs exported", data = stravaIds });
        }

        // POST: api/users/import
        [HttpPost("import")]
        public ActionResult ImportUsers([FromBody] List<User> importedUsers)
        {
            if (importedUsers == null || !importedUsers.Any())
            {
                return BadRequest(new { message = "No users provided for import" });
            }

            int added = 0;
            int skipped = 0;
            int nextId = Users.Count > 0 ? Users.Max(u => u.Id) + 1 : 101;

            foreach (var user in importedUsers)
            {
                // Skip if user with same StravaId already exists
                if (Users.Any(u => u.StravaId.Equals(user.StravaId, StringComparison.OrdinalIgnoreCase)))
                {
                    skipped++;
                    continue;
                }

                user.Id = nextId++;
                user.JoinDate = user.JoinDate == default ? DateTime.Now : user.JoinDate;
                Users.Add(user);
                added++;
            }

            return Ok(new { message = $"Import complete: {added} added, {skipped} skipped (duplicate Strava ID)" });
        }

        // GET: api/users/unsynced
        [HttpGet("unsynced")]
        public ActionResult<IEnumerable<User>> GetUnsyncedUsers([FromQuery] int days = 7)
        {
            var cutoffDate = DateTime.Now.AddDays(-days);
            var unsyncedUsers = Users.Where(u =>
                !u.StravaConnected ||
                u.LastSync == null ||
                u.LastSync < cutoffDate
            );
            return Ok(unsyncedUsers);
        }

        // GET: api/users/by-course/PE101
        [HttpGet("by-course/{courseId}")]
        public ActionResult<IEnumerable<User>> GetUsersByCourse(string courseId)
        {
            var usersInCourse = Users.Where(u =>
                u.EnrolledCourses != null &&
                u.EnrolledCourses.Any(c => c.Equals(courseId, StringComparison.OrdinalIgnoreCase))
            );
            return Ok(usersInCourse);
        }
    }

    // Request models
    public class StatusUpdateRequest
    {
        public string Status { get; set; } = string.Empty;
    }
}
