using GymManagment.Busniess.Entitys;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace GymManagment.Busniess.InterfaceRepository
{
    public interface IMemberShipRepository : IRepository<MemberShip>
    {
        Task<IReadOnlyList<MemberShip>> GetAllActiveMembershipsAsync(Expression<Func<MemberShip, bool>>? expression, CancellationToken ct = default);
    }
}
