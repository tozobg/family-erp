using FERP.Core.Interfaces;
using Microsoft.AspNetCore.Http;

namespace FERP.Services
{
    public class CurrentFamilyService : ICurrentFamilyService
    {
        private const string CurrentFamilyKey = "CurrentFamilyId";

        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentFamilyService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid? GetCurrentFamilyId()
        {
            string? familyId = _httpContextAccessor.HttpContext?
                .Session.GetString(CurrentFamilyKey);

            if (!Guid.TryParse(familyId, out Guid parsedFamilyId))
            {
                return null;
            }

            return parsedFamilyId;
        }

        public void SetCurrentFamily(Guid familyId)
        {
            _httpContextAccessor.HttpContext?
                .Session.SetString(CurrentFamilyKey, familyId.ToString());
        }

        public void ClearCurrentFamily()
        {
            _httpContextAccessor.HttpContext?
                .Session.Remove(CurrentFamilyKey);
        }
    }
}