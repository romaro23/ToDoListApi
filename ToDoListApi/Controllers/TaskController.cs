using Core.Abstractions;
using Microsoft.AspNetCore.Mvc;
using ToDoListApi.Contracts;

namespace ToDoListApi.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class TaskController(ITaskService service) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<List<TaskResponse>>> GetAllTasks()
        {
            var tasks = await service.GetAllTasks();
            var response = tasks
                .Select(task => new TaskResponse(task.TaskId, task.TaskDate, task.TaskName, task.IsCompleted)).ToList();
            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult<Guid>> AddTask([FromBody] TaskRequest request)
        {
            var task = new Core.Models.Task(Guid.NewGuid(), request.TaskDate, request.IsCompleted, request.TaskName);
            var taskId = await service.AddTask(task);
            return Ok(taskId);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<Guid>> UpdateTask(Guid id, [FromBody] TaskRequest request)
        {
            var task = new Core.Models.Task(id, request.TaskDate, request.IsCompleted, request.TaskName);
            var taskId = await service.UpdateTask(task);
            return Ok(taskId);
        }

        [HttpDelete("{id:guid}")]
        public async Task<ActionResult<Guid>> DeleteTask(Guid id)
        {
            var taskId = await service.DeleteTask(id);
            return Ok(taskId);
        }
    }
}
