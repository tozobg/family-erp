
using FERP.Core.DTOs.Input;
using FERP.Core.DTOs.Output;
using FERP.Core.Interfaces;
using FERP.Core.Utilities;
using FERP.Data.Common.Messages;
using FERP.Models;

namespace FERP.Core.Services
{
    public class FinancialAccountService : IFinancialAccountService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFamilyService _familyService;

        public FinancialAccountService(
            IUnitOfWork unitOfWork,
            IFamilyService familyService)
        {
            _unitOfWork = unitOfWork;
            _familyService = familyService;
        }

        public async Task<IEnumerable<FinancialAccountListItemDto>> GetFamilyAccountsAsync(
            Guid userId, Guid familyId)
        {
            bool isActiveMember =
                await _familyService.IsUserActiveMemberAsync(userId, familyId);

            if (!isActiveMember)
            {
                throw new UnauthorizedAccessException(
                    ValidationMessages.NotActiveFamilyMember);
            }

            IEnumerable<FinancialAccount> accounts =
                await _unitOfWork.FinancialAccounts.GetByFamilyIdAsync(familyId);

            return accounts.Select(account => new FinancialAccountListItemDto
            {
                Id = account.Id,
                Name = account.Name,
                Description = account.Description,
                CreatedOn = account.CreatedOn,
                IsActive = account.IsActive
            });
        }

        public async Task CreateAccountAsync(
            Guid userId, Guid familyId, CreateFinancialAccountDto inputModel)
        {
            DtoValidator.Validate(inputModel);

            FamilyMember? familyMember =
                await _unitOfWork.FamilyMembers.GetByUserAndFamilyAsync(
                    userId, familyId);

            if (familyMember == null)
            {
                throw new UnauthorizedAccessException(
                    ValidationMessages.NotActiveFamilyMember);
            }

            FinancialAccount account = new()
            {
                FamilyMemberId = familyMember.Id,
                Name = inputModel.Name,
                Description = inputModel.Description
            };

            await _unitOfWork.FinancialAccounts.AddAsync(account);
            await _unitOfWork.CompleteAsync();
        }
    }
}
