using GymManagment.Busniess.Entitys;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.Busniess.InterfaceRepository
{
    public interface IplanRepository
    {
        Task<IEnumerable<Plan>> GetAllPlansAsync(CancellationToken ct);

        Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct);

        void AddPlan(Plan plan);

        Task<int> UpdatePlanAsync(Plan plan, CancellationToken ct);

        void DeletePlan(int id);
        Task<bool> HasMembershipsAsync(int planId, CancellationToken ct);
        Task<int> savechangesAsync(CancellationToken ct);
    }
}
