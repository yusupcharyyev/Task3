namespace Task3.Entities.Products
{
    public interface IProductRepository
    {
        Task<Product> AddAsync(Product input);

        Task<List<Product>> GetAllAsync();

        Task<Product> GetByIdAsync(int id);

        Task UpdateAsync(Product product);

        Task DeleteAsync(int id);

        Task SaveChangesAsync();
    }
}
