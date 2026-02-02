using ApiMongoDBToDo.Entity;

namespace ApiMongoDBToDo.Repositories.Interface
{
    public interface ITaskRepository
    {
        Task<IEnumerable<Tarefa>> GetAllAsync();
        Task<Tarefa> GetTaskByIdAsync(string id);
        Task CreateTaskAsync(Tarefa tarefa);
        Task UpdateAsync(string id, Tarefa tarefa);
        Task DeleteAsync(string id);
    }
}
