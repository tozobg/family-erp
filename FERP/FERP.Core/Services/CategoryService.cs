using FERP.Core.DTOs.Input;
using FERP.Core.DTOs.Output;
using FERP.Core.Interfaces;
using FERP.Core.Utilities;
using FERP.Data.Common.Messages;
using FERP.Models;
using System.ComponentModel.DataAnnotations;

namespace FERP.Core.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFamilyService _familyService;

        public CategoryService(
            IUnitOfWork unitOfWork,
            IFamilyService familyService)
        {
            _unitOfWork = unitOfWork;
            _familyService = familyService;
        }

        public async Task<IEnumerable<CategoryListItemDto>> GetFamilyCategoriesAsync(
            Guid userId,
            Guid familyId)
        {
            bool isActiveMember = await _familyService.IsUserActiveMemberAsync(
                userId,
                familyId);

            if (!isActiveMember)
            {
                throw new UnauthorizedAccessException(
                    ValidationMessages.NotActiveFamilyMember);
            }

            bool isFamilyAdmin = await _familyService.IsFamilyAdminAsync(userId, familyId);

            if (!isFamilyAdmin)
            {
                throw new UnauthorizedAccessException(
                    ValidationMessages.NotFamilyAdmin);
            }

            var categories = await _unitOfWork.Categories.GetByFamilyIdAsync(familyId);

            return categories.Select(category => new CategoryListItemDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                Type = category.Type,
                IsActive = category.IsActive
            });
        }

        public async Task<CategoryListItemDto> CreateCategoryAsync(
            Guid userId,
            Guid familyId,
            CreateCategoryDto inputModel)
        {
            DtoValidator.Validate(inputModel);

            bool isActiveMember = await _familyService.IsUserActiveMemberAsync(
                userId,
                familyId);

            if (!isActiveMember)
            {
                throw new UnauthorizedAccessException(
                    ValidationMessages.NotActiveFamilyMember);
            }

            bool isFamilyAdmin = await _familyService.IsFamilyAdminAsync(userId, familyId);

            if (!isFamilyAdmin)
            {
                throw new UnauthorizedAccessException(ValidationMessages.NotFamilyAdmin);
            }

            if (!Enum.IsDefined(inputModel.Type))
            {
                throw new ValidationException(ValidationMessages.InvalidCategoryType);
            }

            bool categoryExists = await _unitOfWork.Categories.ExistsByNameAndTypeAsync(
                familyId,
                inputModel.Name.Trim(),
                inputModel.Type);

            if (categoryExists)
            {
                throw new ValidationException(
                    ValidationMessages.CategoryAlreadyExists);
            }

            var category = new Category
            {
                FamilyId = familyId,
                Name = inputModel.Name.Trim(),
                Description = inputModel.Description?.Trim(),
                Type = inputModel.Type
            };

            await _unitOfWork.Categories.AddAsync(category);
            await _unitOfWork.CompleteAsync();

            return new CategoryListItemDto
            {
                Id = category.Id,
                Name = category.Name,
                Description = category.Description,
                Type = category.Type,
                IsActive = category.IsActive
            };
        }
    }
}