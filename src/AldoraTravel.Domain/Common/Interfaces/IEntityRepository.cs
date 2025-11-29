namespace AldoraTravel.Domain.Common.Interfaces;

public interface IEntityRepository<T> where T : BaseEntity
{
    public Task<IEnumerable<T>> GetAllAsync(int page = 1, int pageSize = 10);
    public Task<IEnumerable<T>> GetAllAsync();
    public Task<T?> GetByIdAsync(Guid Id);
    public Task<T?> CreateAsync(T newEntity);
    public Task<T?> UpdateAsync(T updatedEntity);
    public Task Delete(T entity);
    public Task<int> GetCountAsync();
}
