using AldoraTravel.Domain.Interfaces;

namespace AldoraTravel.Domain.Common.Interfaces;

public interface IEntityService<T> : IService where T : BaseEntity
{
    public Task<IEnumerable<T>> GetAllAsync(int page = 1, int pageSize = 10);
    public Task<IEnumerable<T>> GetAllAsync();
    public Task<T?> GetByIdAsync(Guid Id);
    public Task<T?> CreateAsync(T newEntity);
    public Task<T?> UpdateAsync(T updatedEntity);
    public Task DeleteByIdAsync(Guid Id);
    public Task<int> GetCountAsync();
}
