using System.Linq.Expressions;
using GymManagementSystemG02.Entities;

namespace GymManagementSystemG02.Repositories
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default);
    }
}
