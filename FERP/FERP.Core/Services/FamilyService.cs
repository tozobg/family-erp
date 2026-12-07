using FERP.Core.DTOs.Input;
using FERP.Core.DTOs.Output;
using FERP.Core.Interfaces;
using FERP.Core.Utilities;
using FERP.Models;
using FERP.Models.Enums;

namespace FERP.Core.Services
{
    public class FamilyService : IFamilyService
    {
        private readonly IUnitOfWork _unitOfWork;

        public FamilyService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Family> CreateFamilyAsync(Guid userId, CreateFamilyDto inputModel)
        {
            DtoValidator.Validate(inputModel);

            Family family = new()
            {
                Name = inputModel.Name,
                Description = inputModel.Description,
                JoinCode = Guid.NewGuid().ToString("N")[..10]
            };

            await _unitOfWork.Families.AddAsync(family);

            FamilyMember familyMember = new()
            {
                FamilyId = family.Id,
                UserId = userId,
                MemberType = FamilyMemberType.Adult,
                Status = FamilyMemberStatus.Active,
                IsFamilyAdmin = true,
                IsActive = true
            };

            await _unitOfWork.FamilyMembers.AddAsync(familyMember);

            FinancialAccount financialAccount = new()
            {
                FamilyMemberId = familyMember.Id,
                Name = "Personal Account",
                IsActive = true
            };

            await _unitOfWork.FinancialAccounts.AddAsync(financialAccount);

            FamilySettings familySettings = new()
            {
                FamilyId = family.Id,
                CurrencyCode = "EUR"
            };

            await _unitOfWork.FamilySettings.AddAsync(familySettings);

            await _unitOfWork.CompleteAsync();

            return family;
        }

        public async Task<IEnumerable<FamilyListItemDto>> GetUserFamiliesAsync(Guid userId)
        {
            IEnumerable<Family> families = await _unitOfWork.Families.GetByUserIdAsync(userId);

            return families.Select(f => new FamilyListItemDto
            {
                Id = f.Id,
                Name = f.Name,
                Description = f.Description
            });
        }

        public async Task<bool> IsUserActiveMemberAsync(Guid userId, Guid familyId)
        {
            var userFamilies = await _unitOfWork.Families.GetByUserIdAsync(userId);

            return userFamilies.Any(family => family.Id == familyId);
        }

        public async Task<bool> IsFamilyAdminAsync(Guid userId, Guid familyId)
        {
            var familyMember = await _unitOfWork.FamilyMembers.GetByUserAndFamilyAsync(
                userId,
                familyId);

            return familyMember?.IsFamilyAdmin ?? false;
        }
    }
}