
using FERP.Core.DTOs.Input;
using FERP.Core.DTOs.Output;
using FERP.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace FERP.Controllers
{
    [Authorize]
    public class FamiliesController : BaseController
    {
        private readonly IFamilyService _familyService;

        public FamiliesController(IFamilyService familyService)
        {
            _familyService = familyService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            Guid userId = GetUserId();

            IEnumerable<FamilyListItemDto> families =
                await _familyService.GetUserFamiliesAsync(userId);

            return View(families);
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
