using Task3.Entities.Products;

namespace Task3.Entities.Users
{
    public class User : IDeletionAudited
    {
        public User()
        {
            CreationTime = DateTime.UtcNow;
        }

        public int Id { get; set; }
        
        public string UserName { get; set; } = default!;
        
        public string EmailAddress { get; set; } = default!;
        
        public string PasswordHash { get; set; } = default!;

        public DateTime CreationTime { get; private set; }

        public DateTime? LastModificationTime { get; set; }

        public long? DeleterUserId { get; set; }

        public DateTime? DeletionTime { get; set; }

        public bool IsDeleted { get; set; }
    }
}
