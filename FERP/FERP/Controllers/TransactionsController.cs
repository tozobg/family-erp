using FERP.Core.DTOs.Input;
using FERP.Core.Interfaces;
using FERP.Data.Common.Messages;
using FERP.Models.Enums;
using FERP.ViewModels.Transactions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace FERP.Controllers
{
    public class TransactionsController : BaseController
    {
        private readonly ITransactionService _transactionService;
        private readonly ICurrentFamilyService _currentFamilyService;
        private readonly IFinancialAccountService _financialAccountService;
        private readonly ICategoryService _categoryService;

        public TransactionsController(
            ITransactionService transactionService,
            ICurrentFamilyService currentFamilyService,
            IFinancialAccountService financialAccountService,
            ICategoryService categoryService)
        {
            _transactionService = transactionService;
            _currentFamilyService = currentFamilyService;
            _financialAccountService = financialAccountService;
            _categoryService = categoryService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? searchTerm, TransactionType? type, int page = 1)
        {
            Guid? familyId = _currentFamilyService.GetCurrentFamilyId();

            if (familyId == null)
            {
                return RedirectToAction("Index", "Families");
            }

            var transactions = await _transactionService.GetFamilyTransactionsAsync(
                GetUserId(),
                familyId.Value,
                searchTerm,
                type,
                page,
                10);

            var viewModel = new TransactionIndexViewModel
            {
                Transactions = transactions,
                SearchTerm = searchTerm,
                Type = type
            };

            return View(viewModel);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            Guid? familyId = _currentFamilyService.GetCurrentFamilyId();

            if (familyId == null)
            {
                return RedirectToAction("Index", "Families");
            }

            var viewModel = await GetCreateViewModelAsync(GetUserId(), familyId.Value);

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateTransactionViewModel viewModel)
        {
            Guid? familyId = _currentFamilyService.GetCurrentFamilyId();
            if (familyId == null)
            {
                return RedirectToAction("Index", "Families");
            }

            if (!ModelState.IsValid)
            {
                var inputModel = viewModel.InputModel;
                viewModel = await GetCreateViewModelAsync(GetUserId(), familyId.Value);
                viewModel.InputModel = inputModel;
                return View(viewModel);
            }

            try
            {
                await _transactionService.CreateTransactionAsync(GetUserId(), familyId.Value, viewModel.InputModel);
                TempData["SuccessMessage"] = SuccessMessages.TransactionCreated;
                return RedirectToAction(nameof(Index));
            }
            catch (ValidationException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                var inputModel = viewModel.InputModel;
                viewModel = await GetCreateViewModelAsync(GetUserId(), familyId.Value);
                viewModel.InputModel = inputModel;
                return View(viewModel);
            }
        }

        private async Task<CreateTransactionViewModel> GetCreateViewModelAsync(Guid userId, Guid familyId)
        {
            var accounts = (await _financialAccountService.GetFamilyAccountsAsync(userId, familyId))
                .Where(account => account.IsActive);

            var categories = (await _categoryService.GetFamilyCategoriesAsync(userId, familyId))
                .Where(category => category.IsActive);

            return new CreateTransactionViewModel
            {
                FinancialAccounts = accounts.Select(account => new SelectListItem
                {
                    Value = account.Id.ToString(),
                    Text = account.Name
                }),
                IncomeCategories = categories.Where(category => category.Type == TransactionType.Income)
                    .Select(category => new SelectListItem
                    {
                        Value = category.Id.ToString(),
                        Text = category.Name
                    }),
                ExpenseCategories = categories.Where(category => category.Type == TransactionType.Expense)
                    .Select(category => new SelectListItem
                    {
                        Value = category.Id.ToString(),
                        Text = category.Name
                    })
            };
        }
    }
}
