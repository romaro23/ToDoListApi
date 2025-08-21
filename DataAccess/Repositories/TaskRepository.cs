using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Abstractions;
using DataAccess.Entities;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Repositories
{
    public class TaskRepository(ToDoListDbContext context) : ITaskRepository
    {
        public async Task<IEnumerable<Core.Models.Task>> GetAllTasksAsync()
        {
            var taskEntities = await context.Tasks
                .AsNoTracking()
                .ToListAsync();
            var tasks = taskEntities.Select(t => new Core.Models.Task(
                t.TaskId,
                t.TaskDate,
                t.IsCompleted,
                t.TaskName
            )).ToList();
            return tasks;
        }

        public async Task<Guid> AddTaskAsync(Core.Models.Task task)
        {
            var taskEntity = new TaskEntity
            {
                TaskId = task.TaskId,
                TaskDate = task.TaskDate,
                IsCompleted = task.IsCompleted,
                TaskName = task.TaskName
            };
            context.Tasks.Add(taskEntity);
            await context.SaveChangesAsync();
            return taskEntity.TaskId;
        }

        public async Task<Guid> UpdateTaskAsync(Core.Models.Task task)
        {
            await context.Tasks
                .Where(t => t.TaskId == task.TaskId)
                .ExecuteUpdateAsync(u => u
                    .SetProperty(t => t.TaskDate, task.TaskDate)
                    .SetProperty(t => t.IsCompleted, task.IsCompleted)
                    .SetProperty(t => t.TaskName, task.TaskName));
            return task.TaskId;
        }

        public async Task<Guid> DeleteTaskAsync(Guid taskId)
        {
            await context.Tasks
                .Where(t => t.TaskId == taskId)
                .ExecuteDeleteAsync();
            return taskId;
        }
    }
}
