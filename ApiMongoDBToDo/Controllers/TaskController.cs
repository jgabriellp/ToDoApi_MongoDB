using ApiMongoDBToDo.Entity;
using ApiMongoDBToDo.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiMongoDBToDo.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TaskController : ControllerBase
    {
        private readonly ITaskService _taskService;

        public TaskController(ITaskService taskService)
        {
            _taskService = taskService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTasks()
        {
            var tasks = await _taskService.GetAllTasksAsync();
            return Ok(tasks);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTaskById(string id)
        {
            var task = await _taskService.GetTaskByIdAsync(id);

            if (task == null) return NotFound();

            return Ok(task);
        }

        [HttpPost]
        public async Task<IActionResult> CreateTask([FromBody] Tarefa tarefa)
        {
            await _taskService.CreateTaskAsync(tarefa);
            return CreatedAtAction(nameof(GetTaskById), new { id = tarefa.Id }, tarefa);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTask(string id, [FromBody] Tarefa tarefa)
        {
            var existingTask = await _taskService.GetTaskByIdAsync(id);
            
            if (existingTask == null) return NotFound();
            
            await _taskService.UpdateTaskAsync(id, tarefa);
            
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(string id)
        {
            var existingTask = await _taskService.GetTaskByIdAsync(id);
            
            if (existingTask == null) return NotFound();
            
            await _taskService.DeleteTaskAsync(id);
            
            return NoContent();
        }
    }
}
