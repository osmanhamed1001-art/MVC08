using GymManagementG04.Entitys;
using System.Linq.Expressions;

namespace GymManagementG04.Repositorys.Interface
{
    public interface IplanRepository
    {
      Task < IEnumerable<Plan>> GetAllasnyc(Expression<Func<Plan,bool>>? predicate=null,CancellationToken ct=default);

      Task <Plan?> GetById(int id,CancellationToken ct=default);
      Task<int> upDateAsync(CancellationToken ct = default);
    }
}
