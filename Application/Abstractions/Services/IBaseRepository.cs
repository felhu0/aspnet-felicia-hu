namespace Application.Abstractions.Services
{
    public interface IBaseRepository<TEntity> where TEntity : class
    {
        Task<TEntity?> GetByIdAsync(int id);
        Task AddAsync(TEntity entity);
        Task<IEnumerable<TEntity>> GetAllAsync();
        void Remove(TEntity entity);
        Task SaveChangesAsync();
    }
}
