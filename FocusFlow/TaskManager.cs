using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FocusFlow
{
    public class TaskManager
    {
        public List<Task_factory> Tasks { get; private set; } = new List<Task_factory>();

        public void AddTask(string name, string category)
        {
            var task = TaskFactory.CreateTask(category, name);
            Tasks.Add(task);
        }

        public List<Task_factory> GetTasks()
        {
            return Tasks;
        }
    }
}