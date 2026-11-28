using GymManagment.Busniess.Entitys;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymManagment.Busniess.InterfaceRepository
{
    public interface IBookingRepository:IRepository<Booking>
    {
        public Task<IEnumerable<Booking>> GetSessionsbyidAsync(int id, CancellationToken ct);
    }
}
