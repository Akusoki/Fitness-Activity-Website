namespace StravaAdminAPIv2.Models
{
    public class Requirement
    {
        public string Id { get; set; } = string.Empty;  // Course ID, e.g., "PE101"
        public string Course { get; set; } = string.Empty;  // Course name
        public WeeklyRequirement Weekly { get; set; } = new WeeklyRequirement();
        public List<string> Activities { get; set; } = new List<string>();
        public VerificationSettings Verification { get; set; } = new VerificationSettings();
        public GradingBreakdown Grading { get; set; } = new GradingBreakdown();
    }

    public class WeeklyRequirement
    {
        public int Frequency { get; set; }  // Times per week
        public int Duration { get; set; }   // Minutes per session
        public string Intensity { get; set; } = string.Empty;  // "Moderate", "High", etc.
    }

    public class VerificationSettings
    {
        public bool Gps { get; set; }
        public bool HeartRate { get; set; }
        public bool Photo { get; set; }
    }

    public class GradingBreakdown
    {
        public int Completion { get; set; }   // Percentage weight
        public int Intensity { get; set; }    // Percentage weight
        public int Consistency { get; set; }  // Percentage weight
    }
}
