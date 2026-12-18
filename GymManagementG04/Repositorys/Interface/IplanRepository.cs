using GymManagementG04.Entitys;
using GymManagementG04.Repositorys.Classes;
using System.Linq.Expressions;

namespace GymManagementG04.Repositorys.Interface
{
    public interface IplanRepository: IGenericRepository<Plan>
    {
      Task < IEnumerable<Plan>> GetAllasnyc(Expression<Func<Plan,bool>>? predicate=null,CancellationToken ct=default);

      Task <Plan?> GetById(int id,CancellationToken ct=default);
      Task<int> upDateAsync(CancellationToken ct = default);
    }
}
