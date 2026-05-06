using System;
using System.Collections.Generic;
using System.Text;

namespace HabitatTracker.Core
{
    public class Tag
    {
        public int Id {  get; set; }
        public string Name { get; set; }
        public List<HabitTask> Tasks { get; set; }
    }
}
