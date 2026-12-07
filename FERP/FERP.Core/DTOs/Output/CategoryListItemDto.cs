using FERP.Models.Enums;

namespace FERP.Core.DTOs.Output
{
    public class CategoryListItemDto
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public TransactionType Type { get; set; }

        public bool IsActive { get; set; }
    }
}