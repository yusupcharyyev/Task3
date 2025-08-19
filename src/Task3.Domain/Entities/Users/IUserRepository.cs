namespace Task3.Entities.Users
{
    public interface IUserRepository
    {
        Task<User> AddAsync(User user);
        
        Task<User> GetByUserNameAsync(string userName);
        
        Task<User> GetByIdAsync(int id);
        
        Task SaveChangesAsync();
    }
}
