namespace Task3.Entities.Products
{
    public class Product : IDeletionAudited
    {
        public Product()
        {
            CreationTime = DateTime.UtcNow;
        }

        public int Id { get; set; }

        public string Name { get; set; } = default!;

        public string Description { get; set; }

        public decimal Price { get; set; }

        public int Stock { get; set; }

        public DateTime CreationTime { get; private set; }

        public DateTime? LastModificationTime { get; set; }

        public long? DeleterUserId { get; set; }

        public DateTime? DeletionTime { get; set; }

        public bool IsDeleted { get; set; }
    }

    public interface IDeletionAudited
    {
        long? DeleterUserId { get; set; }

        DateTime? DeletionTime { get; set; }

        bool IsDeleted { get; set; }
    }
}
