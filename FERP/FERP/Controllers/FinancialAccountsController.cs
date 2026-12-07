
using FERP.Core.DTOs.Input;
using FERP.Core.DTOs.Output;
using FERP.Core.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FERP.Controllers
{
    public class FinancialAccountsController : BaseController
    {
        private readonly IFinancialAccountService _financialAccountService;
        private readonly ICurrentFamilyService _currentFamilyService;

        public FinancialAccountsController(
            IFinancialAccountService financialAccountService,
            ICurrentFamilyService currentFamilyService)
        {
            _financialAccountService = financialAccountService;
            _currentFamilyService = currentFamilyService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            Guid? familyId = _currentFamilyService.GetCurrentFamilyId();

            if (!familyId.HasValue)
            {
                return RedirectToAction("Index", "Families");
            }

            IEnumerable<FinancialAccountListItemDto> accounts =
                await _financialAccountService.GetFamilyAccountsAsync(
                    GetUserId(), familyId.Value);

            return View(accounts);
        }


        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateFinancialAccountDto inputModel)
        {
            if (!ModelState.IsValid)
            {
                return View(inputModel);
            }

            Guid? familyId = _currentFamilyService.GetCurrentFamilyId();

            if (!familyId.HasValue)
            {
                return RedirectToAction("Index", "Families");
            }

            await _financialAccountService.CreateAccountAsync(
                GetUserId(), familyId.Value, inputModel);

            return RedirectToAction(nameof(Index));
        }
    }
}
