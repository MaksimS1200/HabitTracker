using System;
using System.Collections.Generic;
using System.Text;

namespace HabitatTracker.Core
{
    public class Person
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public List<HabitTask> Tasks { get; set; } = new();
    }
}
