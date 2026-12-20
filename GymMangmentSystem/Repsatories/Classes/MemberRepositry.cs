using GymManagementSystemGroup03;
using GymMangmentSystem.Models.Entities;
using GymMangmentSystem.Repsatories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GymMangmentSystem.Repsatories.Classes;

public class MemberRepositry : IMemberRepository
{
    private readonly GymDbContext _dbContext;

    public MemberRepositry(GymDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    

    public async Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default)
    {
        return await _dbContext.Members.AsNoTracking().ToListAsync(ct);
    }

    public Task<Member?> GetMembersDtailsAsync(int id, CancellationToken ct = default)
    {
        throw new NotImplementedException();
    }

    public async Task<Member?> GetMemberWithMembershipAsync(int id, CancellationToken ct = default)
    {
        return await _dbContext.Members.AsNoTracking()
            .Include(m => m.MemberShipSubscriptions
                .Where(ms => ms.EndDate > DateTime.Now)
                .OrderBy(ms => ms.EndDate)
                .Take(1))
                .ThenInclude(ms => ms.Plan)
            .FirstOrDefaultAsync(m => m.Id == id, ct);
    }
}