using GymSystem.ViewModel.Member;

namespace GymSystem.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default);
        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberid, CancellationToken ct = default);
        Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default);
        Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int memberid , CancellationToken ct = default);
        Task<bool> UpdateMemberDetailAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default);
        Task<bool> RemoveMemberAsync(int memberId, CancellationToken ct = default);



    }
}
