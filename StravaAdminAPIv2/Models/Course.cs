namespace StravaAdminAPIv2.Models
{
    public class Course
    {
        public string Id { get; set; } = string.Empty;  // e.g., "PE101"
        public string Name { get; set; } = string.Empty;
        public int Enrolled { get; set; }
        public List<string> ActivityTypes { get; set; } = new List<string>();
        public string Requirements { get; set; } = string.Empty;  // e.g., "30 mins x 3/week"
        public string Semester { get; set; } = string.Empty;
        public string Department { get; set; } = string.Empty;
        public int SyncRate { get; set; }  // Percentage of students with connected accounts
    }
}
