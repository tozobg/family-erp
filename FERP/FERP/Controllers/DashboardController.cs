using FERP.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FERP.Controllers
{
    public class DashboardController : BaseController
    {
        private readonly ICurrentFamilyService _currentFamilyService;
        private readonly IFamilyService _familyService;

        public DashboardController(
            ICurrentFamilyService currentFamilyService,
            IFamilyService familyService)
        {
            _currentFamilyService = currentFamilyService;
            _familyService = familyService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            Guid userId = GetUserId();

            Guid? familyId = _currentFamilyService.GetCurrentFamilyId();

            if (!familyId.HasValue)
            {
                return RedirectToAction("Index", "Families");
            }

            var families = await _familyService.GetUserFamiliesAsync(userId);

            var selectedFamily = families.FirstOrDefault(
                family => family.Id == familyId.Value);

            if (selectedFamily == null)
            {
                _currentFamilyService.ClearCurrentFamily();
                return Forbid();
            }

            return View(selectedFamily);
        }
    }
}