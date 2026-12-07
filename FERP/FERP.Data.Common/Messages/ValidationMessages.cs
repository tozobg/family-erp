namespace FERP.Data.Common.Messages
{
    public static class ValidationMessages
    {
        public const string CategoryNameRequired = "Category name is required.";

        public const string CategoryAlreadyExists = "A category with this name and type already exists.";

        public const string InvalidCategoryType = "Invalid category type.";

        public const string InvalidAmount = "Amount must be greater than zero.";

        public const string NotActiveFamilyMember = "You are not an active member of this family.";
        public const string InvalidTransactionType = "Invalid transaction type.";

        public const string InvalidFinancialAccount = "The selected financial account is invalid or inactive.";

        public const string InvalidTransactionCategory = "The selected category is invalid, inactive, or has a different transaction type.";

        public const string InvalidTransactionAccountAccess = "You are not allowed to create transactions for this financial account.";

        public const string NotFamilyAdmin = "Only family administrators can manage categories.";
    }
}