using GymMangmentSystem.Services.Classes;
using GymMangmentSystem.Services.Interfaces;
using GymMangmentSystem.viewmodels.Members;
using Microsoft.AspNetCore.Mvc;

namespace GymMangmentSystem.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberServices _memberservice;
       

        public MemberController(IMemberServices memberservice)
        {
            _memberservice = memberservice;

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
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateMemberViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = await _memberservice.CreateMemberAsync(model, ct);

            if (!result)
            {
                ModelState.AddModelError(string.Empty, "A Member with this email or phone number already exists.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Member Created Successfully";
            return RedirectToAction(nameof(Index));
        }
    }
}
