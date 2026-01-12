namespace StravaAdminAPIv2.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string StravaId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;  // "Active", "Pending", "Suspended"
        public DateTime JoinDate { get; set; }
        public string Avatar { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? Department { get; set; }
        public bool StravaConnected { get; set; } = false;
        public DateTime? LastSync { get; set; }
        public List<string>? EnrolledCourses { get; set; }
    }

    public class UserActivity
    {
        public int UserId { get; set; }
        public DateTime Date { get; set; }
        public double DistanceKm { get; set; }
        public int DurationMinutes { get; set; }
        public string ActivityType { get; set; } = string.Empty;  // "Run", "Walk", "Bike", etc.
    }

    public class UserStats
    {
        public int TotalUsers { get; set; }
        public int ActiveUsers { get; set; }
        public int PendingUsers { get; set; }
        public int SuspendedUsers { get; set; }
        public int ConnectedToStrava { get; set; }
    }
}
