namespace FERP.Data.Common
{
    public static class EntityValidation
    {
        public static class Family
        {
            public const int NameMaxLength = 100;

            public const int DescriptionMaxLength = 500;

            public const int JoinCodeMaxLength = 10;
        }

        public static class FinancialAccount
        {
            public const int NameMaxLength = 100;

            public const int DescriptionMaxLength = 500;
        }

        public static class Category
        {
            public const int NameMaxLength = 100;

            public const int DescriptionMaxLength = 500;
        }

        public static class Transaction
        {
            public const int DescriptionMaxLength = 500;

            public const string MinimumAmount = "0.01";

            public const string MaximumAmount = "9999999999999999.99";
        }

        public static class Transfer
        {
            public const int DescriptionMaxLength = 500;
        }

        public static class FamilySettings
        {
            public const int CurrencyCodeMaxLength = 3;
        }

        public static class RecurringTransaction
        {
            public const int NameMaxLength = 200;

            public const int DescriptionMaxLength = 500;
        }
    }
}
