using GymManagementG04.Entitys;
using GymManagementG04.Repositorys.Classes;
using Microsoft.AspNetCore.Components.Forms;
using System.Linq.Expressions;

namespace GymManagementG04.Repositorys.Interface
{
    public interface ITrainerRepository: IGenericRepository<Trainer>
    {
        Task<IEnumerable<Trainer>> GetTrainersAsync(CancellationToken ct =default);
        Task<Trainer?> FirstOrDefaultAsync(Expression<Func<Trainer,bool>> expression,bool Tracking=false, CancellationToken ct = default);

        Task<int> AddTrainerAsync(Trainer trainer,CancellationToken ct = default);

        Task<bool> GetAnyAsync(Expression<Func<Trainer,bool>> expressions,CancellationToken ct = default);

        Task<int> DeleteAsync(Trainer trainers, CancellationToken ct = default);
      
        Task<int> saveasync(CancellationToken ct = default);


       
      









    }
}
