using AutoMapper;
using GymManagment.Busniess.Entitys;
using GymManagment.Busniess.ViewModel.CategoryViewModel;
using GymManagment.Busniess.ViewModel.HealthRecord;
using GymManagment.Busniess.ViewModel.member;
using GymManagment.Busniess.ViewModel.MemberShipViewModel;
using GymManagment.Busniess.ViewModel.PlanView;
using GymManagment.Busniess.ViewModel.SessionViewModel;
using GymManagment.Busniess.ViewModel.TrainerModel;
 
namespace GymManagment.Busniess
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            SessionMapping();
            HealthReacordMapping();
            MemberMapping();
            TrainerMapping();
            CategoryMapping();
            PlanMapping();
            MemberShip();
        }

        private void MemberMapping()
        {
            CreateMap<Member, MemberIndexViewModel>()
         .ForMember(
             dest => dest.DateOfBirth,
                opt => opt.MapFrom(src =>
                    src.DateOfBirth.ToDateTime(TimeOnly.MinValue)))
         .ForMember(
              dest => dest.address,
                    opt => opt.MapFrom(src =>
                            $"{src.Address.City} - {src.Address.BuildingNumber} - {src.Address.Street}"));
            CreateMap<MemberToUpdateViewModel, Member>()
               .ForPath(dest => dest.Address.Street, opt => opt.MapFrom(src => src.Street))
               .ForPath(dest => dest.Address.City, opt => opt.MapFrom(src => src.City))
               .ForPath(dest => dest.Address.BuildingNumber, opt => opt.MapFrom(src => src.BuildingNumber));

            CreateMap<Member, MemberToUpdateViewModel>();

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => DateOnly.FromDateTime(src.DateOfBirth)))
                .ForMember(dest => dest.Address,opt => opt.MapFrom(src => new Address{
                                     City = src.City,
                                     Street = src.Street,
                                     BuildingNumber = src.BuildingNumber}))
                .ForMember(dest => dest.healthRecord,opt => opt.MapFrom(src => src.HealthRecord))
                .ForMember(dest => dest.photo, opt => opt.Ignore());
        }

        private void HealthReacordMapping()
        {
            CreateMap<CreateHealthRecordViewModel, HealthRecord>();

            CreateMap<HealthRecord, CreateHealthRecordViewModel>();
        }

        private void SessionMapping()
        {
            CreateMap<Session, SessionViewModel>()
                .ForMember(
                    dest => dest.CategoryName,
                    opt => opt.MapFrom(src => src.Category.Name))
                .ForMember(
                    dest => dest.TrainerName,
                    opt => opt.MapFrom(src => src.Trainer.Name));

            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<Session, UpdateSessionViewModel>();
            CreateMap<UpdateSessionViewModel, Session>();
        }

        private void TrainerMapping()
        {
            CreateMap<Trainer, TrainerViewModel>()
            .ForMember(dest => dest.DateOfBirth,
                opt => opt.MapFrom(src => src.DateOfBirth.ToDateTime(TimeOnly.MinValue)))
            .ForMember(dest => dest.Street,
                opt => opt.MapFrom(src => src.Address.Street))
            .ForMember(dest => dest.City,
                opt => opt.MapFrom(src => src.Address.City))
            .ForMember(dest => dest.BindingNumber,
                opt => opt.MapFrom(src => src.Address.BuildingNumber))
            .ForMember(dest => dest.Speciality,
             opt => opt.MapFrom(src => src.speciality));

            CreateMap<Trainer, TrainerToUpdateViewModel>();
            CreateMap<TrainerToUpdateViewModel, Trainer>();

            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(
                       dest => dest.DateOfBirth,
                   opt => opt.MapFrom(src => DateOnly.FromDateTime(src.DateOfBirth)))
              .ForPath(dest => dest.Address.City,
                   opt => opt.MapFrom(src => src.City))
              .ForPath(dest => dest.Address.Street,
                   opt => opt.MapFrom(src => src.Street))
              .ForPath(dest => dest.Address.BuildingNumber,
                   opt => opt.MapFrom(src => src.BindingNumber));

        }

        private void CategoryMapping()
        {
            CreateMap<Category, CategoryViewModel>();
        }
        private void PlanMapping()
        {
            CreateMap<Plan, PlanViewModel>();

            CreateMap<UpdatedPlanView, Plan>()
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.PlanName));

            CreateMap<Plan, UpdatedPlanView>()
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Name));

            CreateMap<CreatePlanViewModel, Plan>();
        }

        private void MemberShip()
        {
            CreateMap<MemberShip, MemberShipView>()
                .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan.Name));

            CreateMap<CreateMemberShipViewModel, MemberShip>();
            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();



        }
    }
}
 
 
 