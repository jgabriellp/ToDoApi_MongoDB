using ApiMongoDBToDo.DBSettings;
using ApiMongoDBToDo.Entity;
using ApiMongoDBToDo.Repositories.Interface;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace ApiMongoDBToDo.Repositories.Repository
{
    public class TaskRepository : ITaskRepository
    {
        private readonly IMongoCollection<Tarefa> _collection;

        public TaskRepository(IMongoClient mongoClient, IOptions<MongoDbSettings> settings)
        {
            var database = mongoClient.GetDatabase(settings.Value.DatabaseName);
            _collection = database.GetCollection<Tarefa>("Tarefas");
        }

        public async Task CreateTaskAsync(Tarefa tarefa)
            => await _collection.InsertOneAsync(tarefa);

        public async Task DeleteAsync(string id)
            => await _collection.DeleteOneAsync(t => t.Id == id);

        public async Task<IEnumerable<Tarefa>> GetAllAsync()
            => await _collection.Find(_ => true).ToListAsync();

        public async Task<Tarefa> GetTaskByIdAsync(string id)
            => await _collection.Find(t => t.Id == id).FirstOrDefaultAsync();

        public async Task UpdateAsync(string id, Tarefa tarefa)
            => await _collection.ReplaceOneAsync(t => t.Id == id, tarefa);
    }
}
