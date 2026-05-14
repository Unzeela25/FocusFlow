using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace FocusFlow
{
    public abstract class Task_factory
    {
        public abstract string Name { get; set; }
        public abstract string Category { get; }
        public abstract string GetTaskDetails();
    }
    public class WorkTask : Task_factory
    {
        public override string Name { get; set; }
        public override string Category => "Work";
        public override String GetTaskDetails() => $"Work Task: {Name}";
    }

    public class StudyTask : Task_factory
    {
        public override string Name { get; set; }
        public override  string Category => "Study";
        public override string GetTaskDetails() => $"Study Task: {Name}";
    }

    public class PersonalTask : Task_factory
    {
        public override string Name { get; set; }
        public override string Category => "Personal";
        public override string GetTaskDetails() => $"Personal Task: {Name}";
    }

}
