using FERP.Core.DTOs.Input;
using FERP.Models;

namespace FERP.Core.Interfaces
{
    public interface IFamilyService
    {
        Task<Family> CreateFamilyAsync(
            Guid userId,
            CreateFamilyDto inputModel);
    }
}