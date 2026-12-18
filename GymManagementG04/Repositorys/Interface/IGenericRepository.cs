using GymManagementG04.Entitys;
using System.Linq.Expressions;

namespace GymManagementG04.Repositorys.Interface
{
    public interface IGenericRepository<TEntity>where TEntity : BaseEntity
    {
        Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct);
        Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(TEntity entity, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(TEntity  entity, CancellationToken ct);
        Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);
        Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>>? expression, bool Tracking, CancellationToken ct = default);

        Task<int>CountAsync(Expression<Func<TEntity,bool>> expression, CancellationToken ct = default);
    }
}
