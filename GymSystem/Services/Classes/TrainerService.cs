using AutoMapper;
using GymSystem.Entities;
using GymSystem.Repositories.Classes;
using GymSystem.Repositories.Interfaces;
using GymSystem.Services.Interfaces;
using GymSystem.ViewModel.Member;
using GymSystem.ViewModel.Trainer;


namespace GymSystem.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly ITrainerRepository _trainerRepository;
        private readonly IMapper _mapper;

        public TrainerService(ITrainerRepository trainerRepository , IMapper mapper)
        {
            _trainerRepository = trainerRepository;
            _mapper = mapper;
        }

        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            if (await _trainerRepository.AnyAsync(t => t.Email == model.Email, ct)) return false;
            if (await _trainerRepository.AnyAsync(t => t.Phone == model.Phone, ct)) return false;

            var trainer = _mapper.Map<Trainer>(model);
            trainer.HireDate = DateTime.UtcNow;

            var result = await _trainerRepository.AddAsync(trainer, ct) > 0;
            return result;
        }

        public  async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {
            var Trainers = await _trainerRepository.GetAllAsync(ct);
            return _mapper.Map<IEnumerable<Trainer>, IEnumerable<TrainerViewModel>>(Trainers);

        }
    }
}
