
using System.Security.Claims;
using FERP.Core.DTOs.Input;
using FERP.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace FERP.Controllers
{
    [Authorize]
    public class FamiliesController : Controller
    {
        private readonly IFamilyService _familyService;

        public FamiliesController(IFamilyService familyService)
        {
            _familyService = familyService;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateFamilyDto inputModel)
        {
            if (!ModelState.IsValid)
            {
                return View(inputModel);
            }

            string? userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdValue, out Guid userId))
            {
                return Forbid();
            }

            await _familyService.CreateFamilyAsync(userId, inputModel);

            return RedirectToAction(nameof(Index));
        }
    }
}
