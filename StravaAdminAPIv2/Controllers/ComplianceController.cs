using Microsoft.AspNetCore.Mvc;
using StravaAdminAPIv2.Models;

namespace StravaAdminAPIv2.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComplianceController : ControllerBase
    {
        private readonly ILogger<ComplianceController> _logger;

        public ComplianceController(ILogger<ComplianceController> logger)
        {
            _logger = logger;
        }

        // Sample data - replace with database calls later
        private static List<ComplianceAlert> Alerts = new List<ComplianceAlert>
        {
            new ComplianceAlert
            {
                Id = 1,
                Type = "Unsynced Account",
                Student = "Emily Johnson",
                Course = "PE101",
                Status = "High",
                LastSync = "Never",
                Details = "Student has not connected Strava account",
                IsResolved = false
            },
            new ComplianceAlert
            {
                Id = 2,
                Type = "Suspicious Activity",
                Student = "Michael Chang",
                Course = "PE205",
                Status = "Medium",
                LastSync = "2 days ago",
                Details = "Unusual speed patterns detected",
                IsResolved = false
            },
            new ComplianceAlert
            {
                Id = 3,
                Type = "Privacy Policy",
                Student = "Sarah Wilson",
                Course = "WELL110",
                Status = "Low",
                LastSync = "1 day ago",
                Details = "Privacy policy acceptance pending",
                IsResolved = false
            }
        };

        // GET: api/compliance/stats
        [HttpGet("stats")]
        public ActionResult<ComplianceStats> GetStats()
        {
            var stats = new ComplianceStats
            {
                TotalStudents = 387,
                ConnectedAccounts = 365,
                PrivacyAccepted = 347,
                SuspiciousActivities = Alerts.Count(a => a.Type == "Suspicious Activity" && !a.IsResolved)
            };
            return Ok(stats);
        }

        // GET: api/compliance/alerts
        [HttpGet("alerts")]
        public ActionResult<IEnumerable<ComplianceAlert>> GetAlerts()
        {
            return Ok(Alerts.Where(a => !a.IsResolved));
        }

        // GET: api/compliance/alerts/all
        [HttpGet("alerts/all")]
        public ActionResult<IEnumerable<ComplianceAlert>> GetAllAlerts()
        {
            return Ok(Alerts);
        }

        // GET: api/compliance/alerts/1
        [HttpGet("alerts/{id}")]
        public ActionResult<ComplianceAlert> GetAlert(int id)
        {
            var alert = Alerts.FirstOrDefault(a => a.Id == id);
            if (alert == null)
                return NotFound();
            return Ok(alert);
        }

        // POST: api/compliance/alerts
        [HttpPost("alerts")]
        public ActionResult<ComplianceAlert> CreateAlert([FromBody] ComplianceAlert alert)
        {
            alert.Id = Alerts.Count > 0 ? Alerts.Max(a => a.Id) + 1 : 1;
            alert.IsResolved = false;
            Alerts.Add(alert);
            return CreatedAtAction(nameof(GetAlert), new { id = alert.Id }, alert);
        }

        // PUT: api/compliance/alerts/1
        [HttpPut("alerts/{id}")]
        public IActionResult UpdateAlert(int id, [FromBody] ComplianceAlert updatedAlert)
        {
            var alert = Alerts.FirstOrDefault(a => a.Id == id);
            if (alert == null)
                return NotFound();

            alert.Type = updatedAlert.Type;
            alert.Student = updatedAlert.Student;
            alert.Course = updatedAlert.Course;
            alert.Status = updatedAlert.Status;
            alert.LastSync = updatedAlert.LastSync;
            alert.Details = updatedAlert.Details;
            alert.IsResolved = updatedAlert.IsResolved;

            return NoContent();
        }

        // POST: api/compliance/alerts/1/resolve
        [HttpPost("alerts/{id}/resolve")]
        public IActionResult ResolveAlert(int id)
        {
            var alert = Alerts.FirstOrDefault(a => a.Id == id);
            if (alert == null)
                return NotFound();

            alert.IsResolved = true;
            return Ok(new { message = $"Alert {id} resolved successfully" });
        }

        // POST: api/compliance/alerts/resolve-all
        [HttpPost("alerts/resolve-all")]
        public IActionResult ResolveAllAlerts()
        {
            var unresolvedAlerts = Alerts.Where(a => !a.IsResolved).ToList();
            foreach (var alert in unresolvedAlerts)
            {
                alert.IsResolved = true;
            }
            return Ok(new { message = $"{unresolvedAlerts.Count} alerts resolved successfully" });
        }

        // DELETE: api/compliance/alerts/1
        [HttpDelete("alerts/{id}")]
        public IActionResult DeleteAlert(int id)
        {
            var alert = Alerts.FirstOrDefault(a => a.Id == id);
            if (alert == null)
                return NotFound();

            Alerts.Remove(alert);
            return NoContent();
        }

        // GET: api/compliance/alerts/by-status/High
        [HttpGet("alerts/by-status/{status}")]
        public ActionResult<IEnumerable<ComplianceAlert>> GetAlertsByStatus(string status)
        {
            var filteredAlerts = Alerts.Where(a => a.Status.Equals(status, StringComparison.OrdinalIgnoreCase) && !a.IsResolved);
            return Ok(filteredAlerts);
        }

        // GET: api/compliance/alerts/by-type/Suspicious%20Activity
        [HttpGet("alerts/by-type/{type}")]
        public ActionResult<IEnumerable<ComplianceAlert>> GetAlertsByType(string type)
        {
            var filteredAlerts = Alerts.Where(a => a.Type.Equals(type, StringComparison.OrdinalIgnoreCase) && !a.IsResolved);
            return Ok(filteredAlerts);
        }
    }
}
