using ApiMongoDBToDo.Entity;
using ApiMongoDBToDo.Repositories.Interface;
using ApiMongoDBToDo.Services.Interface;

namespace ApiMongoDBToDo.Services.Service
{
    public class TaskService : ITaskService
    {
        private readonly ITaskRepository _taskRepository;

        public TaskService(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task CreateTaskAsync(Tarefa tarefa)
        {
            if (string.IsNullOrEmpty(tarefa.TaskName))
                throw new Exception("O nome da tarefa não pode ser vazio.");

            await _taskRepository.CreateTaskAsync(tarefa);
        }

        public async Task DeleteTaskAsync(string id)
            => await _taskRepository.DeleteAsync(id);

        public async Task<IEnumerable<Tarefa>> GetAllTasksAsync()
            => await _taskRepository.GetAllAsync();

        public async Task<Tarefa?> GetTaskByIdAsync(string id)
            => await _taskRepository.GetTaskByIdAsync(id);

        public async Task UpdateTaskAsync(string id, Tarefa tarefa)
            => await _taskRepository.UpdateAsync(id, tarefa);
    }
}
