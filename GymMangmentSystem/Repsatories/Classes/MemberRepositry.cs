using GymManagementSystemGroup03;
using GymMangmentSystem.Models.Entities;
using GymMangmentSystem.Repsatories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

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
        return await _dbContext.Members
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public async Task<Member?> GetMemberWithMembershipAsync(int id, CancellationToken ct = default)
    {
        var now = DateTime.Now;

        return await _dbContext.Members
            .AsNoTracking()
            .Include(m => m.address)
            .Include(m => m.MemberShipSubscriptions
                .Where(ms => ms.EndDate > now)
                .OrderBy(ms => ms.EndDate)
                .Take(1))
                .ThenInclude(ms => ms.Plan)
            .FirstOrDefaultAsync(m => m.Id == id, ct);
    }

    public async Task<Member?> GetMemberWithCurrentOrUpcomingMembership(
        int id,
        DateTime referenceDate,
        CancellationToken ct = default)
    {
        return await _dbContext.Members
            .AsNoTracking()
            .Include(m => m.address)
            .Include(m => m.MemberShipSubscriptions
                .Where(ms => ms.EndDate >= referenceDate)
                .OrderBy(ms => ms.StartDate)
                .Take(1))
                .ThenInclude(ms => ms.Plan)
            .FirstOrDefaultAsync(m => m.Id == id, ct);
    }

    public async Task<bool> AnyAsync(Expression<Func<Member, bool>> predicate, CancellationToken ct = default)
    {
        return await _dbContext.Members.AnyAsync(predicate, ct);
    }

    public async Task<int> AddAsync(Member member, CancellationToken ct = default)
    {
        await _dbContext.Members.AddAsync(member, ct);
        return await _dbContext.SaveChangesAsync(ct);
    }

    public async Task<bool> CreateAsync(Member member, CancellationToken ct = default)
    {
        return await AddAsync(member, ct) > 0;
    }
}