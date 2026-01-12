namespace StravaAdminAPIv2.Models
{
    public class ComplianceAlert
    {
        public int Id { get; set; }
        public string Type { get; set; } = string.Empty;  // e.g., "Unsynced Account", "Suspicious Activity", "Privacy Policy"
        public string Student { get; set; } = string.Empty;
        public string Course { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;  // "High", "Medium", "Low"
        public string LastSync { get; set; } = string.Empty;
        public string Details { get; set; } = string.Empty;
        public bool IsResolved { get; set; } = false;
    }
}
