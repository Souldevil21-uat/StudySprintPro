using System;
using System.Collections.Generic;

namespace StudySprintPro
{
    public static class PredictionHelper
    {
        public static double GetAverageMinutes(List<StudySession> sessions)
        {
            if (sessions.Count == 0)
            {
                return 0;
            }

            double totalMinutes = 0;

            foreach (var session in sessions)
            {
                totalMinutes += session.MinutesStudied;
            }

            return totalMinutes / sessions.Count;
        }

        public static string PredictGoalCompletion(List<StudySession> sessions, int targetMinutes, int targetDays)
        {
            if (sessions.Count == 0)
            {
                return "Not enough data to make a prediction.";
            }
            
            double averageMinutes = GetAverageMinutes(sessions);
            double projectedMinutes = averageMinutes * targetDays;

            if (projectedMinutes >= targetMinutes)
            {
                return "Prediction: On Track to meet the goal.";
            }
            else
            {
                return "Prediction: Needs Improvement to meet the goal.";
            }
        }
    }
}