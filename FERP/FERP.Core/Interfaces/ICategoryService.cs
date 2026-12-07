using FERP.Core.DTOs.Input;
using FERP.Core.DTOs.Output;

namespace FERP.Core.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryListItemDto>> GetFamilyCategoriesAsync(
            Guid userId,
            Guid familyId);

        Task<CategoryListItemDto> CreateCategoryAsync(
            Guid userId,
            Guid familyId,
            CreateCategoryDto inputModel);
    }
}