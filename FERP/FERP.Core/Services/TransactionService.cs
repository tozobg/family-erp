
using FERP.Core.DTOs.Input;
using FERP.Core.DTOs.Output;
using FERP.Core.Interfaces;
using FERP.Core.Utilities;
using FERP.Data.Common.Messages;
using FERP.Models;
using FERP.Models.Enums;
using System.ComponentModel.DataAnnotations;

namespace FERP.Core.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFamilyService _familyService;

        public TransactionService(IUnitOfWork unitOfWork, IFamilyService familyService)
        {
            _unitOfWork = unitOfWork;
            _familyService = familyService;
        }

        public async Task<PagedResultDto<TransactionListItemDto>> GetFamilyTransactionsAsync(
    Guid userId,
    Guid familyId,
    string? searchTerm,
    TransactionType? type,
    int page,
    int pageSize)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize is < 1 or > 100 ? 10 : pageSize;

            var familyMember = await _unitOfWork.FamilyMembers.GetByUserAndFamilyAsync(userId, familyId);

            if (familyMember == null)
            {
                throw new UnauthorizedAccessException(ValidationMessages.NotActiveFamilyMember);
            }

            var result = await _unitOfWork.Transactions.GetVisibleTransactionsAsync(
                familyId,
                familyMember.Id,
                familyMember.IsFamilyAdmin,
                familyMember.MemberType,
                searchTerm,
                type,
                page,
                pageSize);

            return new PagedResultDto<TransactionListItemDto>
            {
                Items = result.Items.Select(transaction => new TransactionListItemDto
                {
                    Id = transaction.Id,
                    AccountName = transaction.FinancialAccount.Name,
                    CategoryName = transaction.Category.Name,
                    PerformedByName = transaction.PerformedByFamilyMember.User.UserName ?? "Unknown",
                    Type = transaction.Type,
                    Amount = transaction.Amount,
                    Description = transaction.Description,
                    TransactionDate = transaction.TransactionDate
                }),
                CurrentPage = result.CurrentPage,
                PageSize = result.PageSize,
                TotalCount = result.TotalCount
            };
        }

        public async Task<TransactionListItemDto> CreateTransactionAsync(Guid userId, Guid familyId, CreateTransactionDto inputModel)
        {
            DtoValidator.Validate(inputModel);

            bool isActiveMember = await _familyService.IsUserActiveMemberAsync(userId, familyId);

            if (!isActiveMember)
            {
                throw new UnauthorizedAccessException(ValidationMessages.NotActiveFamilyMember);
            }

            if (inputModel.FinancialAccountId == Guid.Empty ||
                inputModel.CategoryId == Guid.Empty)
            {
                throw new ValidationException(ValidationMessages.InvalidFinancialAccount);
            }

            if (!Enum.IsDefined(inputModel.Type))
            {
                throw new ValidationException(ValidationMessages.InvalidTransactionType);
            }

            if (inputModel.Amount <= 0)
            {
                throw new ValidationException(ValidationMessages.InvalidAmount);
            }

            var familyMember = await _unitOfWork.FamilyMembers.GetByUserAndFamilyAsync(userId, familyId);

            if (familyMember == null)
            {
                throw new UnauthorizedAccessException(ValidationMessages.NotActiveFamilyMember);
            }

            var account = await _unitOfWork.FinancialAccounts.GetByIdAndFamilyIdAsync(inputModel.FinancialAccountId, familyId);

            if (account == null || !account.IsActive)
            {
                throw new ValidationException(ValidationMessages.InvalidFinancialAccount);
            }

            if (!familyMember.IsFamilyAdmin && account.FamilyMemberId != familyMember.Id)
            {
                bool canAccessAccount = false;

                if (familyMember.MemberType == FamilyMemberType.Adult)
                {
                    var accountOwner = await _unitOfWork.FamilyMembers.GetByIdAsync(account.FamilyMemberId);

                    canAccessAccount = accountOwner != null &&
                        accountOwner.IsActive &&
                        accountOwner.Status == FamilyMemberStatus.Active &&
                        accountOwner.MemberType == FamilyMemberType.Child;
                }

                if (!canAccessAccount)
                {
                    throw new ValidationException(ValidationMessages.InvalidTransactionAccountAccess);
                }
            }

            var category = await _unitOfWork.Categories.GetByIdAndFamilyIdAsync(inputModel.CategoryId, familyId);

            if (category == null || !category.IsActive || category.Type != inputModel.Type)
            {
                throw new ValidationException(ValidationMessages.InvalidTransactionCategory);
            }

            var transaction = new Transaction
            {
                FinancialAccountId = account.Id,
                PerformedByFamilyMemberId = familyMember.Id,
                CategoryId = category.Id,
                Type = inputModel.Type,
                Amount = inputModel.Amount,
                Description = inputModel.Description?.Trim(),
                TransactionDate = inputModel.TransactionDate
            };

            await _unitOfWork.Transactions.AddAsync(transaction);
            await _unitOfWork.CompleteAsync();

            return new TransactionListItemDto
            {
                Id = transaction.Id,
                AccountName = account.Name,
                CategoryName = category.Name,
                PerformedByName = familyMember.User.UserName ?? "Unknown",
                Type = transaction.Type,
                Amount = transaction.Amount,
                Description = transaction.Description,
                TransactionDate = transaction.TransactionDate
            };
        }
    }
}
