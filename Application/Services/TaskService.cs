using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Abstractions;

namespace Application.Services
{
    public class TaskService(ITaskRepository repository) : ITaskService
    {
        public async Task<IEnumerable<Core.Models.Task>> GetAllTasks()
        {
            return await repository.GetAllTasksAsync();
        }
        public async Task<Guid> AddTask(Core.Models.Task task)
        {
            return await repository.AddTaskAsync(task);
        }
        public async Task<Guid> UpdateTask(Core.Models.Task task)
        {
            return await repository.UpdateTaskAsync(task);
        }
        public async Task<Guid> DeleteTask(Guid taskId)
        {
            return await repository.DeleteTaskAsync(taskId);
        }
    }
}
