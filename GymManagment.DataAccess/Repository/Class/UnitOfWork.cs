using GymManagment.Busniess.Entitys;
using GymManagment.Busniess.InterfaceRepository;
using GymManagment.Busniess.Attatchments;
using GymDbContext = GymManagment.DataAccess.AppDpContext.AppDpContext;

namespace GymManagment.DataAccess.Repository.Class
{
    public class UnitOfWork : IunitOfWork
    {
        private readonly GymDbContext _db;
        private readonly Dictionary<string, object> _repository = [];
        private readonly IAttatchmentServices _attatchmentServices;
       
        public IsessionRepository Isession { get;}

        public IMemberShipRepository _memberShipRepository { get; }
        public IBookingRepository bookingRepository { get; }

 
        public UnitOfWork(GymDbContext db, IsessionRepository _Isession,
                                 IMemberShipRepository memberShipRepository,
                                 IAttatchmentServices attatchmentServices,
                                 IBookingRepository bookingRepository)
        {
            _db = db;
            Isession = _Isession;
            _memberShipRepository = memberShipRepository;
            _attatchmentServices = attatchmentServices;
           this.bookingRepository = bookingRepository;
        }


        public IRepository<TEntity> GetRepositorys<TEntity>() where TEntity : BaseEntity, new()
        {
            var typename = typeof(TEntity).Name;
            if (_repository.TryGetValue(typename, out object? repository))
            return (IRepository<TEntity>)repository;
            else {

                var Repo = new Repository<TEntity>(_db);
                _repository[typename]=Repo;
                return Repo;
            }
        }

        public async Task<int> savechangesasync(CancellationToken ct)
        {
           return await _db.SaveChangesAsync(ct);
        }
    }
}
