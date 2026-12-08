namespace FERP.Data.Seeding.Contracts
{
    public interface IDemoDataSeeder
    {
        Task SeedCategoriesAsync();

        Task SeedTransactionsAsync();
    }
}