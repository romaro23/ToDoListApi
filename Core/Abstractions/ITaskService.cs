using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Abstractions
{
    public interface ITaskService
    {
        Task<IEnumerable<Core.Models.Task>> GetAllTasks();
        Task<Guid> AddTask(Core.Models.Task task);
        Task<Guid> UpdateTask(Core.Models.Task task);
        Task<Guid> DeleteTask(Guid taskId);
    }
}
