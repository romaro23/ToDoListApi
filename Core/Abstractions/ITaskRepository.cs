using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Core.Abstractions
{
    public interface ITaskRepository
    {
        Task<IEnumerable<Models.Task>> GetAllTasksAsync();
        Task<Guid> AddTaskAsync(Models.Task task);
        Task<Guid> UpdateTaskAsync(Models.Task task);
        Task<Guid> DeleteTaskAsync(Guid taskId);
    }
}
