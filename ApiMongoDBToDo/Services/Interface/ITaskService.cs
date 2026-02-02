using ApiMongoDBToDo.Entity;

namespace ApiMongoDBToDo.Services.Interface
{
    public interface ITaskService
    {
        Task<IEnumerable<Tarefa>> GetAllTasksAsync();
        Task<Tarefa?> GetTaskByIdAsync(string id);
        Task CreateTaskAsync(Tarefa tarefa);
        Task UpdateTaskAsync(string id, Tarefa tarefa);
        Task DeleteTaskAsync(string id);
    }
}
