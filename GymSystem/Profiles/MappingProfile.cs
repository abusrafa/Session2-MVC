using AutoMapper;
using GymSystem.Entities;
using GymSystem.ViewModel.Member;
using GymSystem.ViewModel.Trainer;

namespace GymSystem.Profiles
{
    public class MappingProfile : Profile
    {

        public MappingProfile()
        {
            MapMember();
            MapTrainer();
        }


        private void MapMember()
        {
            //From Member to MemberViewModel
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()));

            //From Member to MemberDetailsViewModel
            CreateMap<Member, MemberDetailsViewModel>()
                .ForMember(d => d.Address, o => o.MapFrom(s => $"{s.Address.BuildingNumber}-{s.Address.Street}-{s.Address.City}"))
                .ForMember(d => d.PlanName, o => o.MapFrom(s => s.MemberSubscriptions.Select(mp => mp.Plan.Name).FirstOrDefault()))
                .ForMember(d => d.MembershipStartDate, o => o.MapFrom(s => s.MemberSubscriptions.Any()
                ? s.MemberSubscriptions.First().StartDate.ToShortDateString() : null))
                .ForMember(d => d.MembershipEndDate, o => o.MapFrom(s => s.MemberSubscriptions.Any()
                ? s.MemberSubscriptions.First().EndDate.ToShortDateString() : null))
                .ForMember(d => d.MembershipStatus, o => o.Ignore());

            //From CreateMemberViewModel to Member

            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(d => d.Address, o => o.MapFrom(s => new Address
                {
                    BuildingNumber = s.BuildingNumber,
                    Street = s.Street,
                    City = s.City
                }));

            //From Member to UpdateMemberViewModel
            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address.BuildingNumber))
                .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street))
                .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City));
            //From UpdateMemberViewModel to Member
            CreateMap<UpdateMemberViewModel, Member>()
                .ForMember(D => D.Name, O => O.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;
                    dest.UpdatedAt = DateTime.Now;
                });


        }


        private void MapTrainer()
        {
            // From Trainer to TrainerViewModel
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.Specialties, opt => opt.MapFrom(src => src.Specialties.ToString()));

            //// From Trainer to TrainerDetailsViewModel
            //CreateMap<Trainer, TrainerDetailsViewModel>()
            //    .ForMember(d => d.Address, o => o.MapFrom(s =>
            //        s.Address == null
            //            ? string.Empty
            //            : $"{s.Address.BuildingNumber}-{s.Address.Street}-{s.Address.City}"))
            //    .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth.ToString("yyyy-MM-dd")))
            //    .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender.ToString()))
            //    .ForMember(d => d.Specialties, o => o.MapFrom(s => s.Specialties.ToString()));

            // From CreateTrainerViewModel to Trainer
            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(d => d.Address, o => o.MapFrom(s => new Address
                {
                    BuildingNumber = s.BuildingNumber,
                    Street = s.Street,
                    City = s.City
                }))
                .ForMember(d => d.HireDate, o => o.MapFrom(_ => DateTime.UtcNow));
        }
    }
}
