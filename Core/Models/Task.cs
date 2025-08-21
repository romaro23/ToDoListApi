using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models
{
    public class Task
    {
        public Guid TaskId { get; set; }
        public DateOnly TaskDate { get; set; }
        public string TaskName { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }

        public Task(Guid taskId, DateOnly taskDate, bool isCompleted, string taskName)
        {
            TaskId = taskId;
            TaskDate = taskDate;
            IsCompleted = isCompleted;
            TaskName = taskName;
        }
    }
}
