
using FERP.Core.DTOs.Input;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace FERP.ViewModels.Transactions
{
    public class CreateTransactionViewModel
    {
        public CreateTransactionDto InputModel { get; set; } = new();

        public IEnumerable<SelectListItem> FinancialAccounts { get; set; }
            = new List<SelectListItem>();

        public IEnumerable<SelectListItem> IncomeCategories { get; set; }
            = new List<SelectListItem>();

        public IEnumerable<SelectListItem> ExpenseCategories { get; set; }
            = new List<SelectListItem>();
    }
}
