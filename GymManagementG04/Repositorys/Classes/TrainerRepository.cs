using GymManagementG04.DbContexts;
using GymManagementG04.Entitys;
using GymManagementG04.Repositorys.Interface;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymManagementG04.Repositorys.Classes
{
    public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
        
    {
        private readonly GymDbContext _gymDb;

        public TrainerRepository(GymDbContext gymDb):base(gymDb)
        {
            _gymDb = gymDb;
        }
         public async Task<IEnumerable<Trainer>> GetTrainersAsync(CancellationToken ct = default)
        {
            return await _gymDb.Trainers.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Trainer?> FirstOrDefaultAsync(Expression<Func<Trainer, bool>> expression, bool Tracking = false, CancellationToken ct = default)
        {
            return Tracking ?
                          await _gymDb.Trainers.FirstOrDefaultAsync(expression, ct) :
                         await _gymDb.Trainers.AsNoTracking().FirstOrDefaultAsync(expression, ct);

        }
        public async Task<bool> GetAnyAsync(Expression<Func<Trainer, bool>> expressions, CancellationToken ct = default)
        {
           return await _gymDb.Trainers.AnyAsync(expressions, ct);
        }

        public async Task<int> AddTrainerAsync(Trainer trainer, CancellationToken ct = default)
        {
                 _gymDb.Add(trainer);
                return await SaveAsync(ct);
        }

        public async Task<int> DeleteAsync(Trainer trainers, CancellationToken ct = default)
        {
            _gymDb.Remove(trainers);
            return await SaveAsync(ct);
        }

        public async Task<int> saveasync(CancellationToken ct = default)
        {
            return await SaveAsync(ct);
        }


        private async Task<int> SaveAsync(CancellationToken ct = default)
        {
            try
            {
               return await _gymDb.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex) 
            {
                Console.WriteLine(ex.Message);
            return 0;
            }
        }

    }
}
