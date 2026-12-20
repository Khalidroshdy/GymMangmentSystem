using GymMangmentSystem.Services.Classes;
using GymMangmentSystem.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GymMangmentSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberServices _memberservice;
        public MemberController(IMemberServices memberservice) {
            _memberservice= memberservice;

        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberservice.GetMembersAsync(ct);
            return View(members);
        }
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var member = await _memberservice.GetMemberDetailsAsync(id, ct);
            if (member is null)
                return NotFound();

            return View(member);
        }
    }
}
