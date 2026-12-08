
using FERP.Core.DTOs.Input;
using FERP.Core.DTOs.Output;
using FERP.Core.Interfaces;
using FERP.Data.Seeding.Contracts;
using FERP.Models;
using FERP.Models.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;

namespace FERP.Data.Seeding
{
    public class DemoDataSeeder : IDemoDataSeeder
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IConfiguration _configuration;
        private readonly IFamilyService _familyService;
        private readonly ICategoryService _categoryService;
        private readonly IFinancialAccountService _financialAccountService;
        private readonly ITransactionService _transactionService;

        public DemoDataSeeder(
            UserManager<ApplicationUser> userManager,
            IConfiguration configuration,
            IFamilyService familyService,
            ICategoryService categoryService,
            IFinancialAccountService financialAccountService,
            ITransactionService transactionService)
        {
            _userManager = userManager;
            _configuration = configuration;
            _familyService = familyService;
            _categoryService = categoryService;
            _financialAccountService = financialAccountService;
            _transactionService = transactionService;
        }

        public async Task SeedCategoriesAsync()
        {
            string adminEmail = _configuration["UserSeed:AdminAccount:Email"]
                ?? throw new InvalidOperationException("Admin email is not configured.");

            var adminUser = await _userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                return;
            }

            IEnumerable<FamilyListItemDto> families =
                await _familyService.GetUserFamiliesAsync(adminUser.Id);

            FamilyListItemDto? family = families.FirstOrDefault();

            if (family == null)
            {
                return;
            }

            IEnumerable<FinancialAccountListItemDto> accounts = await _financialAccountService.GetFamilyAccountsAsync(
                    adminUser.Id, family.Id);

            FinancialAccountListItemDto? account = accounts.FirstOrDefault(a =>
                a.Name == "Personal Account" && a.IsActive);

            if (account == null)
            {
                return;
            }

            IEnumerable<CategoryListItemDto> existingCategories =
                await _categoryService.GetFamilyCategoriesAsync(adminUser.Id, family.Id);

            var categoryDefinitions = new[]
            {
                new CreateCategoryDto
                {
                    Name = "Salary",
                    Description = "Monthly employment income",
                    Type = TransactionType.Income
                },
                new CreateCategoryDto
                {
                    Name = "Freelance",
                    Description = "Income from freelance work",
                    Type = TransactionType.Income
                },
                new CreateCategoryDto
                {
                    Name = "Other Income",
                    Description = "Other sources of income",
                    Type = TransactionType.Income
                },
                new CreateCategoryDto
                {
                    Name = "Groceries",
                    Description = "Food and household essentials",
                    Type = TransactionType.Expense
                },
                new CreateCategoryDto
                {
                    Name = "Bills",
                    Description = "Utilities and monthly bills",
                    Type = TransactionType.Expense
                },
                new CreateCategoryDto
                {
                    Name = "Transport",
                    Description = "Transportation expenses",
                    Type = TransactionType.Expense
                },
                new CreateCategoryDto
                {
                    Name = "Healthcare",
                    Description = "Medical and healthcare expenses",
                    Type = TransactionType.Expense
                },
                new CreateCategoryDto
                {
                    Name = "Entertainment",
                    Description = "Leisure and entertainment",
                    Type = TransactionType.Expense
                },
                new CreateCategoryDto
                {
                    Name = "Shopping",
                    Description = "Personal and household shopping",
                    Type = TransactionType.Expense
                }
            };

            foreach (CreateCategoryDto category in categoryDefinitions)
            {
                bool alreadyExists = existingCategories.Any(existing =>
                    existing.Name.Equals(category.Name, StringComparison.OrdinalIgnoreCase)
                    && existing.Type == category.Type);

                if (alreadyExists)
                {
                    continue;
                }

                await _categoryService.CreateCategoryAsync(
                    adminUser.Id,
                    family.Id,
                    category);
            }
        }

        private async Task<bool> DemoTransactionsExistAsync(
            Guid userId,
            Guid familyId)
        {
            const int pageSize = 100;
            int page = 1;

            PagedResultDto<TransactionListItemDto> result;

            do
            {
                result = await _transactionService.GetFamilyTransactionsAsync(
                    userId,
                    familyId,
                    "[FERP-DEMO]",
                    null,
                    page,
                    pageSize);

                if (result.Items.Any(t =>
                    t.Description?.Contains(
                        "[FERP-DEMO]",
                        StringComparison.OrdinalIgnoreCase) == true))
                {
                    return true;
                }

                page++;
            }
            while (page <= result.TotalPages);

            return false;
        }

        public async Task SeedTransactionsAsync()
        {
            string adminEmail = _configuration["UserSeed:AdminAccount:Email"]
                ?? throw new InvalidOperationException("Admin email is not configured.");

            ApplicationUser? adminUser = await _userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                return;
            }

            IEnumerable<FamilyListItemDto> families =
                await _familyService.GetUserFamiliesAsync(adminUser.Id);

            FamilyListItemDto? family = families.FirstOrDefault();

            if (family == null)
            {
                return;
            }

            bool transactionsExist = await DemoTransactionsExistAsync(
                adminUser.Id, family.Id);

            if (transactionsExist)
            {
                return;
            }

            IEnumerable<FinancialAccountListItemDto> accounts =
                await _financialAccountService.GetFamilyAccountsAsync(
                    adminUser.Id, family.Id);

            FinancialAccountListItemDto? account = accounts.FirstOrDefault(a =>
                a.Name == "Personal Account" && a.IsActive);

            if (account == null)
            {
                return;
            }

            IEnumerable<CategoryListItemDto> categories =
                await _categoryService.GetFamilyCategoriesAsync(
                    adminUser.Id, family.Id);

            var demoTransactions = new[]
            {
        // Income
        (TransactionType.Income, "Salary", 3200m, "Monthly salary - September", 90),
        (TransactionType.Income, "Salary", 3200m, "Monthly salary - October", 60),
        (TransactionType.Income, "Salary", 3200m, "Monthly salary - November", 30),
        (TransactionType.Income, "Salary", 3200m, "Monthly salary - December", 2),
        (TransactionType.Income, "Freelance", 450m, "Website development project", 82),
        (TransactionType.Income, "Freelance", 600m, "Freelance design project", 48),
        (TransactionType.Income, "Freelance", 350m, "Consulting work", 18),
        (TransactionType.Income, "Other Income", 120m, "Cashback and rewards", 72),
        (TransactionType.Income, "Other Income", 200m, "Gift received", 35),
        (TransactionType.Income, "Freelance", 500m, "Additional freelance work", 5),

        // Expenses
        (TransactionType.Expense, "Groceries", 145.80m, "Weekly groceries", 88),
        (TransactionType.Expense, "Groceries", 92.40m, "Supermarket shopping", 76),
        (TransactionType.Expense, "Groceries", 168.20m, "Monthly food shopping", 63),
        (TransactionType.Expense, "Groceries", 115.60m, "Weekly groceries", 49),
        (TransactionType.Expense, "Groceries", 134.90m, "Supermarket shopping", 32),
        (TransactionType.Expense, "Groceries", 156.30m, "Monthly food shopping", 16),
        (TransactionType.Expense, "Bills", 120m, "Electricity bill", 84),
        (TransactionType.Expense, "Bills", 65m, "Water bill", 70),
        (TransactionType.Expense, "Bills", 89.50m, "Internet and phone", 55),
        (TransactionType.Expense, "Bills", 135m, "Electricity bill", 25),
        (TransactionType.Expense, "Transport", 45m, "Fuel", 80),
        (TransactionType.Expense, "Transport", 32.50m, "Public transport", 58),
        (TransactionType.Expense, "Transport", 60m, "Fuel", 38),
        (TransactionType.Expense, "Healthcare", 28m, "Pharmacy", 68),
        (TransactionType.Expense, "Healthcare", 75m, "Medical checkup", 22),
        (TransactionType.Expense, "Entertainment", 35m, "Cinema tickets", 74),
        (TransactionType.Expense, "Entertainment", 48m, "Dinner out", 43),
        (TransactionType.Expense, "Entertainment", 55m, "Weekend activities", 12),
        (TransactionType.Expense, "Shopping", 89.90m, "Household supplies", 52),
        (TransactionType.Expense, "Shopping", 149.99m, "Clothing", 28),
        (TransactionType.Expense, "Shopping", 64.50m, "Home accessories", 8)
    };

            foreach (var transaction in demoTransactions)
            {
                CategoryListItemDto? category = categories.FirstOrDefault(c =>
                    c.Name == transaction.Item2 && c.Type == transaction.Item1);

                if (category == null)
                {
                    throw new InvalidOperationException(
                        $"Demo category '{transaction.Item2}' was not found.");
                }

                CreateTransactionDto transactionDto = new()
                {
                    FinancialAccountId = account.Id,
                    CategoryId = category.Id,
                    Type = transaction.Item1,
                    Amount = transaction.Item3,
                    Description = $"[FERP-DEMO] {transaction.Item4}",
                    TransactionDate = DateTime.Today.AddDays(-transaction.Item5)
                };

                await _transactionService.CreateTransactionAsync(
                    adminUser.Id,
                    family.Id,
                    transactionDto);
            }
        }
    }
}
