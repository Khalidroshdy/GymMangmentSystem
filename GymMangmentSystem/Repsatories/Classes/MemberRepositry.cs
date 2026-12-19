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
}