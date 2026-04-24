using System;

namespace StudySprintPro
{
    // This class represents a study goal.
    // It also inherits from StudyItem, showing inheritance in the program.
    public class StudyGoal : StudyItem
    {
        // The target number of minutes the user wants to study.
        public int TargetMinutes { get; set; }

        // The number of days for the goal period.
        public int TargetDays { get; set; }

        public StudyGoal() : base()
        {
            TargetMinutes = 0;
            TargetDays = 7;
        }

        public StudyGoal(string title, int targetMinutes, int targetDays) : base(title)
        {
            TargetMinutes = targetMinutes;
            TargetDays = targetDays;
        }

        public override string GetSummary()
        {
            return $"{Title} - Goal: {TargetMinutes} minutes in {TargetDays} days";
        }
    }
}