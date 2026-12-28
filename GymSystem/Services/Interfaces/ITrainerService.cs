using GymSystem.Entities;
using GymSystem.ViewModel.Member;
using GymSystem.ViewModel.Trainer;

namespace GymSystem.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default);

        Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default);

    }
}
