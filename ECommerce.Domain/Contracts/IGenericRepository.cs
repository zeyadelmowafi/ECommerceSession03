using ECommerce.Domain.Entities.Common;
using System.Linq.Expressions;
using ECommerce.Domain.Specifications;

namespace ECommerce.Domain.Contracts;

public interface IGenericRepository<TEntity, TKey> where TEntity : BaseEntity<TKey> where TKey : notnull
{
    Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default, params Expression<Func<TEntity, object>>[] includes);
    Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default, params Expression<Func<TEntity, object>>[] includes);
    Task<IReadOnlyList<TEntity>> GetAllWithSpecAsync(ISpecification<TEntity> specification, CancellationToken ct = default);
    Task<TEntity?> GetByIdWithSpecAsync(ISpecification<TEntity> specification, CancellationToken ct = default);
    Task<int> CountAsync(ISpecification<TEntity> specification, CancellationToken ct = default);
    void Add(TEntity entity);
    void Update(TEntity entity);
    void Remove(TEntity entity);
}
