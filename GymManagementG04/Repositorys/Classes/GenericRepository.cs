using GymManagementG04.DbContexts;
using GymManagementG04.Entitys;
using GymManagementG04.Repositorys.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementG04.Repositorys.Classes
{
    public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly GymDbContext _gymDbContext;

        public GenericRepository(GymDbContext gymDbContext)
        {
            _gymDbContext = gymDbContext;
        }

        public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct)
        {
            return await _gymDbContext.Set<TEntity>().AsNoTracking().ToListAsync(ct);
            
        }

        public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _gymDbContext.Set<TEntity>().FindAsync(id,ct);
           
        } 

        public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
        {
            _gymDbContext.Add(entity);
            return await SaveAsync();
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            return await SaveAsync();
        }

        public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct)
        {
            _gymDbContext.Remove(entity);
            return await SaveAsync(ct);
        }

        public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> expression, bool Tracking=false, CancellationToken ct = default)
        {
            return Tracking ?
                 await _gymDbContext.Set<TEntity>().FirstOrDefaultAsync(expression, ct) :
                await _gymDbContext.Set<TEntity>().AsNoTracking().FirstOrDefaultAsync(expression, ct);


        }

        public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
        {
          return await  _gymDbContext.Set<TEntity>().AnyAsync(predicate, ct) ;

            
        }


       


        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {

                return await _gymDbContext.SaveChangesAsync(ct);

            }
            catch (DbUpdateException ex) 
            {
                Console.WriteLine(ex.Message);
                return 0;
            }
        }

        public async Task<int> CountAsync(Expression<Func<TEntity, bool>>? expression, CancellationToken ct = default)
        {
            return expression is null ?
                await _gymDbContext.Set<TEntity>().CountAsync(ct):
                await _gymDbContext.Set<TEntity>().CountAsync(expression,ct);
        }
    }
}
