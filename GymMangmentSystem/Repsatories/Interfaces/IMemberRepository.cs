namespace GymMangmentSystem.Repsatories.Interfaces
{
    public interface IMemberRepository
    {
        Task <IEnumerable <Models.Entities.Member>> GetAllMembersAsync(CancellationToken ct=default);
    }
}
