using AutoMapper;

using MVC05.Enteties;
using MVC05.ViewModels.Members;
using MVC05.ViewModels.MemberShips;
using MVC05.ViewModels.Trainers;
using MVC06.ViewModels.MemberShips;
using MVC06.ViewModels.Sessions;

namespace MVC05.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapMemberShip();
            MapTrainer();
            MapSession();
        }
        private void MapMember()
        {
            //mapping rules
            //<source><destination>
            CreateMap<Member, MemberViewModel>()
                .ForMember(d => d.Gender, opt => opt.MapFrom(s => s.Gender.ToString()))
                ;
            //d=distination ,, s=source
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(d => d.Gender, opt => opt.MapFrom(s => s.Gender.ToString()))
                .ForMember(d => d.DateOfBirth, opt => opt.MapFrom(s => s.DateOfBirth.ToString()))
                .ForMember(d => d.Address, opt => opt.MapFrom(s => $"{s.Address.BuildingNumber} - {s.Address.Street} - {s.Address.City}"))
                .ForMember(d => d.PlanName, opt => opt.MapFrom(s => s.plans.Any() ? s.plans.First().plan.Name : null))
                .ForMember(d => d.MemberShipStatus, opt => opt.MapFrom(s => s.plans.Any() ? s.plans.First().Status : null))
                .ForMember(d => d.MemberShipStartDate, opt => opt.MapFrom(s => s.plans.Any() ? s.plans.First().StartDate.ToString() : null))
                .ForMember(d => d.MemberShipEndDate, opt => opt.MapFrom(s => s.plans.Any() ? s.plans.First().EndDate.ToString() : null))
                ;
            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(d => d.BuildingNumber, opt => opt.MapFrom(s => s.Address.BuildingNumber))
                .ForMember(d => d.City, opt => opt.MapFrom(s => s.Address.City))
                .ForMember(d => d.Street, opt => opt.MapFrom(s => s.Address.Street))
                ;
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(d => d.Address, opt => opt.MapFrom(s => new Address()
                {
                    BuildingNumber = s.BuildingNumber,
                    Street = s.Street,
                    City = s.City
                }))
                ;
            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(d => d.Name, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                    dest.UpdateAt = DateTime.Now;
                })
                ;
        }
        private void MapMemberShip()
        {
            CreateMap<MemberShip, MemberShipsViewModel>()
                .ForMember(d=>d.MemberName,opt=>opt.MapFrom(s=>s.member.Name))
                .ForMember(d=>d.PlanName,opt=>opt.MapFrom(s=>s.plan.Name))
                ;
            CreateMap<Member, MemberSelectListViewModel>();
            CreateMap<Plan, PlanSelectListViewModel>();
        }
        private void MapTrainer()
        {
            // Index cards
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(D => D.Speciality, opt => opt.MapFrom(S => S.Speciality.ToString()))
                .ForMember(D => D.Address, opt => opt.MapFrom(S => $"{S.Address.BuildingNumber} - {S.Address.Street} - {S.Address.City}"))
                ;

            // Details + Delete pages
            CreateMap<Trainer, TrainerDetailsViewModel>()
                .ForMember(D => D.Speciality, opt => opt.MapFrom(S => S.Speciality.ToString()))
                .ForMember(D => D.Address, opt => opt.MapFrom(S => $"{S.Address.BuildingNumber} - {S.Address.Street} - {S.Address.City}"))
                .ForMember(D => D.Gender, opt => opt.MapFrom(S => S.Gender.ToString()))
                .ForMember(D => D.DateOfBirth, opt => opt.MapFrom(S => S.DateOfBirth.HasValue ? S.DateOfBirth.Value.ToString("dd/MM/yyyy") : null))
                .ForMember(D => D.HireDate, opt => opt.MapFrom(S => S.CreatedAt.ToString("dd MMM yyyy")))
                .ForMember(D => D.HasSessions, opt => opt.Ignore())
                ;

            // Create: ViewModel --> Entity
            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(D => D.Address, opt => opt.MapFrom(S => new Address()
                {
                    BuildingNumber = S.BuildingNumber,
                    City = S.City,
                    Street = S.Street
                }));

            // Edit (GET): Entity --> ViewModel
            CreateMap<Trainer, UpdateTrainerViewModel>()
                .ForMember(D => D.BuildingNumber, opt => opt.MapFrom(S => S.Address.BuildingNumber))
                .ForMember(D => D.City, opt => opt.MapFrom(S => S.Address.City))
                .ForMember(D => D.Street, opt => opt.MapFrom(S => S.Address.Street))
                ;

            // Edit (POST): ViewModel --> existing Entity (name can't change)
            CreateMap<UpdateTrainerViewModel, Trainer>()
                .ForMember(D => D.Name, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.City = src.City;
                    dest.Address.Street = src.Street;
                    dest.UpdateAt = DateTime.Now;
                });
        }
        private void MapSession()
        {
            // Index + Details + Delete
            CreateMap<Session, SessionViewModel>()
                .ForMember(D => D.TrainerId, opt => opt.MapFrom(S => S.trainerId))
                .ForMember(D => D.TrainerName, opt => opt.MapFrom(S => S.trainer.Name))
                ;

            // Trainer dropdown
            CreateMap<Trainer, TrainerSelectListViewModel>();

            // Create
            CreateMap<CreateSessionViewModel, Session>()
                .ForMember(D => D.trainerId, opt => opt.MapFrom(S => S.TrainerId))
                .ForMember(D => D.trainer, opt => opt.Ignore())
                ;

            // Edit (GET) : entity --> form
            CreateMap<Session, UpdateSessionViewModel>()
                .ForMember(D => D.TrainerId, opt => opt.MapFrom(S => S.trainerId))
                ;

            // Edit (POST) : form --> tracked entity
            CreateMap<UpdateSessionViewModel, Session>()
                .ForMember(D => D.trainerId, opt => opt.MapFrom(S => S.TrainerId))
                .ForMember(D => D.trainer, opt => opt.Ignore())
                .AfterMap((src, dest) => dest.UpdateAt = DateTime.Now)
                ;
        }
    }
}
