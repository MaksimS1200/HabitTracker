using System;
using System.Collections.Generic;
using System.Text;

namespace HabitatTracker.Core
{
    public class HabitTask
    {
        public int Id {  get; set; }
        public string Title { get; set; }
        public string? Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? DueDate { get; set; }

        public int PersonId { get; set; }
        public Person? Person { get; set; }
        public List<Tag> Tags { get; set; } = new();
    }
}
