using AutoMapper;
using GymManagment.Busniess.Entitys;
using GymManagment.Busniess.InterfaceRepository;
using GymManagment.Busniess.ViewModel.TrainerModel;
 
namespace GymManagment.Busniess.Services.TrainerServices
{
    public class TrainerService : ITrainerService
    {
        public readonly ITrainerRepository _Trainer;
        public readonly IMapper mapper;
        public readonly IRepository<Session> _session;

        public TrainerService(IRepository<Session> session, ITrainerRepository Trainer, IMapper _mapper)
        {
            _session = session;
            _Trainer = Trainer;
            mapper = _mapper;
        }
        public async Task<bool> RemoveTrainerAsync(int trainerId, CancellationToken ct = default)
        {
            var trainer = await _Trainer.GetById(trainerId, ct);

            if (trainer == null)
                return false;
            if (await HasActiveSessionAsync(trainerId))
                return false;

            _Trainer.Delete(trainer);

            await _Trainer.Savechanges(ct);

            return true;
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel createTrainer, string applicationUserId)
        {
            if (await IsEmailExistAsync(createTrainer.Email)) return false;

            if (await IsPhoneExistAsync(createTrainer.Phone)) return false;

            var trainer = mapper.Map<Trainer>(createTrainer);

            trainer.TrainerApplicationUserId = applicationUserId;

            await _Trainer.AddAsync(trainer); 

            await _Trainer.Savechanges(); return true;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var result = await _Trainer.GetAllTrainersWithSpecializationAsync(ct);

            if (result is null)   return Enumerable.Empty<TrainerViewModel>();
            
            return mapper.Map<IEnumerable<TrainerViewModel>>(result);
        }

        public async Task<TrainerViewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken ct = default)
        {
            var result = await _Trainer.GetTrainerWithSpecializationByIdAsync(trainerId, ct);

            if (result == null) return null;

            return mapper.Map<TrainerViewModel>(result);
        }

        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int trainerId, CancellationToken ct = default)
        {
            var res = await _Trainer.GetById(trainerId, ct);

            if(res==null)return null;

            var Vmap = mapper.Map<TrainerToUpdateViewModel>(res);

            return Vmap;
         }


        public async Task<bool> UpdateTrainerDetailsAsync(TrainerToUpdateViewModel updatedTrainer, int trainerId, CancellationToken ct = default)
        {
            var res = await _Trainer.GetById(trainerId, ct);
            
            if (res == null) return false;

            if (await _Trainer.Exsits(t => t.Email == updatedTrainer.Email && t.Id != trainerId, ct)) return false;
            
            if (await _Trainer.Exsits(t => t.Phone == updatedTrainer.Phone && t.Id != trainerId, ct)) return false;
            
            mapper.Map(updatedTrainer, res);

            return await _Trainer.Updated(res);

         }
        #region MethodHelper
        public async Task<bool> IsEmailExistAsync(string email)
        {
            return await _Trainer.Exsits(m => m.Email == email);
        }

        public async Task<bool> IsPhoneExistAsync(string phone)
        {
            return await _Trainer.Exsits(p => p.Phone == phone);
        }

        public async Task<bool> HasActiveSessionAsync(int trainerId)
        {
            return await _session.Exsits(s =>
                s.TrainerId == trainerId &&
                s.StartDate <= DateTime.Now &&
                s.EndDate >= DateTime.Now);
        }

        #endregion
    }
}
