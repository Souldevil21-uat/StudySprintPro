using System;

namespace StudySprintPro
{
    public class StudySession : StudyItem
    {
        public string Subject { get; set; }
        public int MinutesStudied { get; set; }
        public string ProductivityRating { get; set; }

        public StudySession() : base()
        {
            Subject = "";
            MinutesStudied = 0;
            ProductivityRating = "Average";
        }

        public StudySession(string title, string subject, int minutesStudied, string productivityRating) : base(title)
        {
            Subject = subject;
            MinutesStudied = minutesStudied;
            ProductivityRating = productivityRating;
        }

        public override string GetSummary()
        {
            return $"{Title} - {Subject} for {MinutesStudied} minutes, productivity {ProductivityRating}";
        }
    }
}