using System;

namespace StudySprintPro
{
    // This base class represents any kind of study-related item in the program.
    // It gives shared properties that can be reused by child classes.
    public class StudyItem
    {
        // The unique ID for the object.
        public int Id { get; set; }

        // A title or name for the study item.
        public string Title { get; set; }

        // The date associated with the item.
        public DateTime DateCreated { get; set; }

        // Default constructor.
        public StudyItem()
        {
            Title = "";
            DateCreated = DateTime.Now;
        }

        // Constructor that allows values to be set when the object is created.
        public StudyItem(string title)
        {
            Title = title;
            DateCreated = DateTime.Now;
        }

        // Virtual method so child classes can override how they describe themselves.
        public virtual string GetSummary()
        {
            return $"{Title} created on {DateCreated.ToShortDateString()}";
        }
    }
}
