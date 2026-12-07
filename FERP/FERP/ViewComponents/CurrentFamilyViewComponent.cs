
using System.Security.Claims;
using FERP.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FERP.ViewComponents
{
    public class CurrentFamilyViewComponent : ViewComponent
    {
        private readonly ICurrentFamilyService _currentFamilyService;
        private readonly IFamilyService _familyService;

        public CurrentFamilyViewComponent(
            ICurrentFamilyService currentFamilyService,
            IFamilyService familyService)
        {
            _currentFamilyService = currentFamilyService;
            _familyService = familyService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            if (HttpContext.User.Identity?.IsAuthenticated != true)
            {
                return Content(string.Empty);
            }

            string? userIdValue = HttpContext.User
                .FindFirstValue(ClaimTypes.NameIdentifier);

            if (!Guid.TryParse(userIdValue, out Guid userId))
            {
                return Content(string.Empty);
            }

            Guid? familyId = _currentFamilyService.GetCurrentFamilyId();

            if (!familyId.HasValue)
            {
                return Content(string.Empty);
            }

            var families = await _familyService.GetUserFamiliesAsync(userId);

            var selectedFamily = families.FirstOrDefault(
                family => family.Id == familyId.Value);

            if (selectedFamily == null)
            {
                _currentFamilyService.ClearCurrentFamily();
                return Content(string.Empty);
            }

            return View(selectedFamily);
        }
    }
}
