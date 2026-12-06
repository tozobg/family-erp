namespace FERP.Core.Interfaces
{
    public interface ICurrentFamilyService
    {
        Guid? GetCurrentFamilyId();

        void SetCurrentFamily(Guid familyId);

        void ClearCurrentFamily();
    }
}