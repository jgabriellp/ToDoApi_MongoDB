using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ApiMongoDBToDo.Entity
{
    public class Tarefa
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
        //public string Id { get; set; } = null!;
        public string TaskName { get; set; } = null!;
        public string TaskContent { get; set; }
    }
}
