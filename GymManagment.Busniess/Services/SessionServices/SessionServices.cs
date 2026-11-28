using AutoMapper;
 using GymManagment.Busniess.ResultPattern;
using GymManagment.Busniess.ViewModel.CategoryViewModel;
using GymManagment.Busniess.ViewModel.SessionViewModel;
using GymManagment.Busniess.ViewModel.TrainerModel;
using GymManagment.Busniess.Entitys;
using ResultPatternClass = GymManagment.Busniess.ResultPattern.ResultPattern;
using GymManagment.Busniess.InterfaceRepository;
using GymManagment.Busniess.Enum;

namespace GymManagment.Busniess.Services.SessionServices
{
    public class SessionServices : IsessionServices
    {
        public readonly IunitOfWork _IUOFW;
        public readonly IMapper AutoMapper;
        public IsessionRepository _IsessionRepository;

        public SessionServices(
            IunitOfWork iUOFW,
            IMapper autoMapper,
            IsessionRepository IsessionRepositor)
        {
            _IUOFW = iUOFW;
            AutoMapper = autoMapper;
            _IsessionRepository = IsessionRepositor;
        }

        public async Task<ResultPatternClass> CreateSession(
            CreateSessionViewModel createSession,
            CancellationToken ct)
        {
            if (createSession.EndDate <= createSession.StartDate)
                return ResultPatternClass.Validation("End date must be after start date");

            if (createSession.StartDate <= DateTime.Now)
                return ResultPatternClass.Validation("Start date must be in the future");

            if (createSession.Capacity < 1 || createSession.Capacity > 25)
                return ResultPatternClass.Validation("Capacity must be between 1 and 25");

            var trainer = await _IUOFW
                .GetRepositorys<Trainer>()
                .GetById(createSession.TrainerId, ct);

            if (trainer is null)
                return ResultPatternClass.NotFound("Trainer not found");

            var category = await _IUOFW
                .GetRepositorys<Category>()
                .GetById(createSession.CategoryId, ct);

            if (category is null)
                return ResultPatternClass.NotFound("Category not found");

            var isValid = System.Enum.TryParse<Speciality>(
                category.Name,
                true,
                out var categorySpeciality);

            if (!isValid || trainer.speciality != categorySpeciality)
                return ResultPatternClass.Validation(
                    "Trainer speciality does not match category");

            var session = AutoMapper.Map<Session>(createSession);

            await _IUOFW
                .GetRepositorys<Session>()
                .AddAsync(session);

            var res = await _IUOFW.savechangesasync(ct);

            if (res <= 0)
                return ResultPatternClass.Fail("Session could not be created");

            return ResultPatternClass.OK();
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSession(
            CancellationToken ct)
        {
            var session = await _IUOFW.Isession
                .GetAllSessionWithTrainerAndCategory(ct);

            if (session == null || !session.Any())
                return Enumerable.Empty<SessionViewModel>();

            var mapSession = session.Select(s => new SessionViewModel
            {
                Id = s.Id,
                Description = s.Description,
                Capacity = s.Capacity,
                StartDate = s.StartDate,
                EndDate = s.EndDate,
                TrainerName = s.Trainer.Name,
                CategoryName = s.Category.Name
            }).ToList();

            foreach (var m in mapSession)
            {
                var bookedCount =
                    await _IUOFW.Isession.GetCountOfBooked(m.Id, ct);

                m.AvailableSlots = m.Capacity - bookedCount;
            }

            return mapSession;
        }

        public async Task<IEnumerable<CategoryViewModel>> GetCategory(
            CancellationToken ct = default)
        {
            var result = await _IUOFW
                .GetRepositorys<Category>()
                .GetAllAsync(ct);

            return AutoMapper.Map<IEnumerable<CategoryViewModel>>(result);
        }

        public async Task<ResultPattern<SessionViewModel?>> GetSessionByid(
            int SessionId,
            CancellationToken ct)
        {
            var result = await _IsessionRepository
                .GetSessionByIdWithTrainerAndCategory(SessionId, ct);

            if (result == null)
                return ResultPattern<SessionViewModel?>.NotFound("Session Not Found");
            else
            {
                var Mapp = AutoMapper.Map<SessionViewModel?>(result);

                if (Mapp == null)
                {
                    return ResultPattern<SessionViewModel?>.NotFound("Session Not Found");
                }

                Mapp.AvailableSlots =
                    await _IUOFW.Isession.GetCountOfBooked(Mapp.Id, ct);

                return ResultPattern<SessionViewModel?>.Ok(Mapp);
            }
        }

        public async Task<IEnumerable<TrainerViewModel>> GetTrainers(
            CancellationToken ct = default)
        {
            var repository = _IUOFW.GetRepositorys<Trainer>();

            var result = await repository.GetAllAsync(ct);

            return AutoMapper.Map<IEnumerable<TrainerViewModel>>(result);
        }

        public async Task<ResultPattern<UpdateSessionViewModel?>> GetSessionToUpdate(
            int id,
            CancellationToken ct)
        {
            var result = await _IUOFW
                .GetRepositorys<Session>()
                .GetById(id, ct);

            if (result == null)
                return ResultPattern<UpdateSessionViewModel?>.NotFound(
                    "Session Is Not Found");

            if (result.StartDate <= DateTime.Now)
                return ResultPattern<UpdateSessionViewModel?>.Fail(
                    "Cannot Update Session That Has Already Started");

            var BookingCount =
                await _IUOFW.Isession.GetCountOfBooked(id, ct);

            if (BookingCount > 0)
                return ResultPattern<UpdateSessionViewModel?>.Fail(
                    "Cannot Update Session That Has Already Booking");

            var UpdateMapp =
                AutoMapper.Map<UpdateSessionViewModel>(result);

            return ResultPattern<UpdateSessionViewModel?>.Ok(UpdateMapp);
        }

        public async Task<ResultPatternClass> UpdateSession(
            int id,
            UpdateSessionViewModel CSVM,
            CancellationToken ct)
        {
            var result = await _IUOFW.Isession.GetById(id, ct);

            if (result == null)
                return ResultPatternClass.NotFound("Session Is Not Found");

            if (result.StartDate <= DateTime.Now)
                return ResultPatternClass.Fail(
                    "Cannot Update Session That Has Already Started");

            if (CSVM.StartDate >= CSVM.EndDate)
                return ResultPatternClass.Fail(
                    "Cannot Update Session End Date Must Be After Start Date");

            if (CSVM.StartDate <= DateTime.Now)
                return ResultPatternClass.Fail(
                    "Start Date Must Be In The Future");

            var BookingCount =
                await _IUOFW.Isession.GetCountOfBooked(id, ct);

            if (BookingCount > 0)
                return ResultPatternClass.Fail(
                    "Cannot Update Session That Has Already Booking");

            var trainer = await _IUOFW
                .GetRepositorys<Trainer>()
                .GetById(CSVM.TrainerId, ct);

            if (trainer == null)
                return ResultPatternClass.NotFound("Trainer Is Not Found");

            var Category = await _IUOFW
                .GetRepositorys<Category>()
                .GetById(CSVM.CategoryId, ct);

            if (Category == null)
                return ResultPatternClass.NotFound("Category Is Not Found");

            var isValid = System.Enum.TryParse<Speciality>(
                Category.Name,
                true,
                out var categorySpeciality);

            if (!isValid || trainer.speciality != categorySpeciality)
                return ResultPatternClass.Validation(
                    "Cannot Assign Session To This Trainer");

            AutoMapper.Map(CSVM, result);
            result.UpdatedAt = DateTime.Now;

            var save = await _IUOFW.Isession.Updated(result);

            return save
                ? ResultPatternClass.OK()
                : ResultPatternClass.Fail("Updated Failed Session");
        }

        public async Task<ResultPatternClass> RemoveSessionAsync(
            int id,
            CancellationToken ct)
        {
            var Session = await _IUOFW
                .GetRepositorys<Session>()
                .GetById(id, ct);

            if (Session == null)
                return ResultPatternClass.NotFound("Session Is Not Found");

            var BookingCount =
                await _IUOFW.Isession.GetCountOfBooked(id, ct);

            if (BookingCount > 0)
                return ResultPatternClass.Fail(
                    "Cannot Delete Session That Has Already Booking");

            // 2. التحقق هل الجلسة بدأت بالفعل
            if (Session.StartDate <= DateTime.Now)
                return ResultPatternClass.Fail(
                    "Cannot Delete Session That Has Already Started");

            _IUOFW.GetRepositorys<Session>().Delete(Session);

            var Isdeleted = await _IUOFW.savechangesasync(ct);

            return Isdeleted > 0
                ? ResultPatternClass.OK()
                : ResultPatternClass.Fail("Failed To Delete Session");
        }
    }
}