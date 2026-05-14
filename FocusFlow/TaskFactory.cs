using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FocusFlow
{
    public static class TaskFactory
    {
        public static Task_factory CreateTask(string category, string name)
        {
            switch (category)
            {
                case "Work":
                    return new WorkTask { Name = name };
                case "Study":
                    return new StudyTask { Name = name };
                case "Personal":
                    return new PersonalTask { Name = name };
                default:
                    throw new ArgumentException("Invalid category");
            }
        }


    }
}