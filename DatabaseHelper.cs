using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace StudySprintPro
{
    // This helper class simulates a database using JSON files.
    // It allows saving and loading StudySession and StudyGoal objects.
    public static class DatabaseHelper
    {
        // File paths for storing data locally.
        private static string sessionFile = "sessions.json";
        private static string goalFile = "goals.json";

        // This method ensures that the JSON files exist before use.
        public static void InitializeDatabase()
        {
            // If the session file does not exist, create an empty list and save it.
            if (!File.Exists(sessionFile))
            {
                File.WriteAllText(sessionFile, JsonSerializer.Serialize(new List<StudySession>()));
            }

            // If the goal file does not exist, create an empty list and save it.
            if (!File.Exists(goalFile))
            {
                File.WriteAllText(goalFile, JsonSerializer.Serialize(new List<StudyGoal>()));
            }
        }

        // =========================
        // STUDY SESSION METHODS
        // =========================

        // Save a new StudySession into the JSON file.
        public static void InsertStudySession(StudySession session)
        {
            // Load existing sessions
            List<StudySession> sessions = GetStudySessions();

            // Add the new session to the list
            sessions.Add(session);

            // Save updated list back to file
            File.WriteAllText(sessionFile, JsonSerializer.Serialize(sessions, new JsonSerializerOptions { WriteIndented = true }));
        }

        // Retrieve all StudySession objects from the JSON file.
        public static List<StudySession> GetStudySessions()
        {
            string json = File.ReadAllText(sessionFile);

            return JsonSerializer.Deserialize<List<StudySession>>(json);
        }

        // =========================
        // STUDY GOAL METHODS
        // =========================

        // Save a new StudyGoal into the JSON file.
        public static void InsertStudyGoal(StudyGoal goal)
        {
            // Load existing goals
            List<StudyGoal> goals = GetStudyGoals();

            // Add the new goal to the list
            goals.Add(goal);

            // Save updated list back to file
            File.WriteAllText(goalFile, JsonSerializer.Serialize(goals, new JsonSerializerOptions { WriteIndented = true }));
        }

        // Retrieve all StudyGoal objects from the JSON file.
        public static List<StudyGoal> GetStudyGoals()
        {
            string json = File.ReadAllText(goalFile);

            return JsonSerializer.Deserialize<List<StudyGoal>>(json);
        }
    }
}
