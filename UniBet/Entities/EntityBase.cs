namespace UniBet.Entities
{
    public class EntityBase
    {
        public Guid Id {get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? RemovedAt { get; set; }


        public EntityBase()
        { 
            this.Id = Guid.NewGuid(); // Generate a new unique identifier for each entity
        }

    }
}
