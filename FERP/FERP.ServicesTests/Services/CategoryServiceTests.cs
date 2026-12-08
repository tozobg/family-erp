using FERP.Core.DTOs.Input;
using FERP.Core.Interfaces;
using FERP.Core.Services;
using FERP.Models;
using FERP.Models.Enums;
using Moq;
using System.ComponentModel.DataAnnotations;

namespace FERP.ServicesTests.Services
{
    [TestFixture]
    public class CategoryServiceTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock = null!;
        private Mock<ICategoryRepository> _categoryRepositoryMock = null!;
        private Mock<IFamilyService> _familyServiceMock = null!;
        private CategoryService _categoryService = null!;

        [SetUp]
        public void SetUp()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _categoryRepositoryMock = new Mock<ICategoryRepository>();
            _familyServiceMock = new Mock<IFamilyService>();

            _unitOfWorkMock
                .Setup(x => x.Categories)
                .Returns(_categoryRepositoryMock.Object);

            _categoryService = new CategoryService(
                _unitOfWorkMock.Object,
                _familyServiceMock.Object);
        }


        [Test]
        public async Task GetFamilyCategoriesAsync_WhenUserIsFamilyAdmin_ReturnsCategories()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();

            var categories = new List<Category>
            {
                new()
                {
                    FamilyId = familyId,
                    Name = "Food",
                    Description = "Food expenses",
                    Type = TransactionType.Expense
                },
                new()
                {
                    FamilyId = familyId,
                    Name = "Salary",
                    Description = "Monthly income",
                    Type = TransactionType.Income
                }
            };

            _familyServiceMock
                .Setup(x => x.IsUserActiveMemberAsync(userId, familyId))
                .ReturnsAsync(true);

            _familyServiceMock
                .Setup(x => x.IsFamilyAdminAsync(userId, familyId))
                .ReturnsAsync(true);

            _categoryRepositoryMock
                .Setup(x => x.GetByFamilyIdAsync(familyId))
                .ReturnsAsync(categories);

            // Act
            var result = (await _categoryService.GetFamilyCategoriesAsync(
                userId,
                familyId)).ToList();

            // Assert
            Assert.That(result, Has.Count.EqualTo(2));
            Assert.That(result[0].Name, Is.EqualTo("Food"));
            Assert.That(result[0].Description, Is.EqualTo("Food expenses"));
            Assert.That(result[0].Type, Is.EqualTo(TransactionType.Expense));
            Assert.That(result[0].IsActive, Is.True);

            Assert.That(result[1].Name, Is.EqualTo("Salary"));
            Assert.That(result[1].Type, Is.EqualTo(TransactionType.Income));

            _categoryRepositoryMock.Verify(
                x => x.GetByFamilyIdAsync(familyId),
                Times.Once);
        }

        [Test]
        public void GetFamilyCategoriesAsync_WhenUserIsNotActiveMember_ThrowsUnauthorizedAccessException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();

            _familyServiceMock
                .Setup(x => x.IsUserActiveMemberAsync(userId, familyId))
                .ReturnsAsync(false);

            // Act & Assert
            Assert.ThrowsAsync<UnauthorizedAccessException>(
                async () => await _categoryService.GetFamilyCategoriesAsync(
                    userId,
                    familyId));

            _categoryRepositoryMock.Verify(
                x => x.GetByFamilyIdAsync(It.IsAny<Guid>()),
                Times.Never);

            _familyServiceMock.Verify(
                x => x.IsFamilyAdminAsync(It.IsAny<Guid>(), It.IsAny<Guid>()),
                Times.Never);
        }

        [Test]
        public void GetFamilyCategoriesAsync_WhenUserIsNotFamilyAdmin_ThrowsUnauthorizedAccessException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();

            _familyServiceMock
                .Setup(x => x.IsUserActiveMemberAsync(userId, familyId))
                .ReturnsAsync(true);

            _familyServiceMock
                .Setup(x => x.IsFamilyAdminAsync(userId, familyId))
                .ReturnsAsync(false);

            // Act & Assert
            Assert.ThrowsAsync<UnauthorizedAccessException>(
                async () => await _categoryService.GetFamilyCategoriesAsync(
                    userId,
                    familyId));

            _categoryRepositoryMock.Verify(
                x => x.GetByFamilyIdAsync(It.IsAny<Guid>()),
                Times.Never);
        }

        [Test]
        public async Task CreateCategoryAsync_WhenInputIsValid_CreatesCategory()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();

            var inputModel = new CreateCategoryDto
            {
                Name = "  Groceries  ",
                Description = "  Food expenses  ",
                Type = TransactionType.Expense
            };

            _familyServiceMock
                .Setup(x => x.IsUserActiveMemberAsync(userId, familyId))
                .ReturnsAsync(true);

            _familyServiceMock
                .Setup(x => x.IsFamilyAdminAsync(userId, familyId))
                .ReturnsAsync(true);

            _categoryRepositoryMock
                .Setup(x => x.ExistsByNameAndTypeAsync(
                    familyId,
                    "Groceries",
                    TransactionType.Expense))
                .ReturnsAsync(false);

            // Act
            var result = await _categoryService.CreateCategoryAsync(
                userId,
                familyId,
                inputModel);

            // Assert
            Assert.That(result.Name, Is.EqualTo("Groceries"));
            Assert.That(result.Description, Is.EqualTo("Food expenses"));
            Assert.That(result.Type, Is.EqualTo(TransactionType.Expense));
            Assert.That(result.IsActive, Is.True);
            Assert.That(result.Id, Is.Not.EqualTo(Guid.Empty));

            _categoryRepositoryMock.Verify(
                x => x.AddAsync(It.Is<Category>(c =>
                    c.FamilyId == familyId &&
                    c.Name == "Groceries" &&
                    c.Description == "Food expenses" &&
                    c.Type == TransactionType.Expense)),
                Times.Once);

            _unitOfWorkMock.Verify(
                x => x.CompleteAsync(),
                Times.Once);
        }

        [Test]
        public void CreateCategoryAsync_WhenUserIsNotActiveMember_ThrowsUnauthorizedAccessException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();

            var inputModel = new CreateCategoryDto
            {
                Name = "Groceries",
                Type = TransactionType.Expense
            };

            _familyServiceMock
                .Setup(x => x.IsUserActiveMemberAsync(userId, familyId))
                .ReturnsAsync(false);

            // Act & Assert
            Assert.ThrowsAsync<UnauthorizedAccessException>(
                async () => await _categoryService.CreateCategoryAsync(
                    userId,
                    familyId,
                    inputModel));

            _categoryRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<Category>()),
                Times.Never);

            _unitOfWorkMock.Verify(
                x => x.CompleteAsync(),
                Times.Never);
        }

        [Test]
        public void CreateCategoryAsync_WhenUserIsNotFamilyAdmin_ThrowsUnauthorizedAccessException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();

            var inputModel = new CreateCategoryDto
            {
                Name = "Groceries",
                Type = TransactionType.Expense
            };

            _familyServiceMock
                .Setup(x => x.IsUserActiveMemberAsync(userId, familyId))
                .ReturnsAsync(true);

            _familyServiceMock
                .Setup(x => x.IsFamilyAdminAsync(userId, familyId))
                .ReturnsAsync(false);

            // Act & Assert
            Assert.ThrowsAsync<UnauthorizedAccessException>(
                async () => await _categoryService.CreateCategoryAsync(
                    userId,
                    familyId,
                    inputModel));

            _categoryRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<Category>()),
                Times.Never);

            _unitOfWorkMock.Verify(
                x => x.CompleteAsync(),
                Times.Never);
        }

        [Test]
        public void CreateCategoryAsync_WhenNameIsTooShort_ThrowsValidationException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();

            var inputModel = new CreateCategoryDto
            {
                Name = "A",
                Type = TransactionType.Expense
            };

            // Act & Assert
            Assert.ThrowsAsync<ValidationException>(
                async () => await _categoryService.CreateCategoryAsync(
                    userId,
                    familyId,
                    inputModel));

            _familyServiceMock.Verify(
                x => x.IsUserActiveMemberAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<Guid>()),
                Times.Never);

            _categoryRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<Category>()),
                Times.Never);
        }

        [Test]
        public void CreateCategoryAsync_WhenCategoryTypeIsInvalid_ThrowsValidationException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();

            var inputModel = new CreateCategoryDto
            {
                Name = "Groceries",
                Type = (TransactionType)999
            };

            _familyServiceMock
                .Setup(x => x.IsUserActiveMemberAsync(userId, familyId))
                .ReturnsAsync(true);

            _familyServiceMock
                .Setup(x => x.IsFamilyAdminAsync(userId, familyId))
                .ReturnsAsync(true);

            // Act & Assert
            Assert.ThrowsAsync<ValidationException>(
                async () => await _categoryService.CreateCategoryAsync(
                    userId,
                    familyId,
                    inputModel));

            _categoryRepositoryMock.Verify(
                x => x.ExistsByNameAndTypeAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<string>(),
                    It.IsAny<TransactionType>()),
                Times.Never);

            _categoryRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<Category>()),
                Times.Never);
        }

        [Test]
        public void CreateCategoryAsync_WhenCategoryAlreadyExists_ThrowsValidationException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();

            var inputModel = new CreateCategoryDto
            {
                Name = "Groceries",
                Type = TransactionType.Expense
            };

            _familyServiceMock
                .Setup(x => x.IsUserActiveMemberAsync(userId, familyId))
                .ReturnsAsync(true);

            _familyServiceMock
                .Setup(x => x.IsFamilyAdminAsync(userId, familyId))
                .ReturnsAsync(true);

            _categoryRepositoryMock
                .Setup(x => x.ExistsByNameAndTypeAsync(
                    familyId,
                    inputModel.Name,
                    inputModel.Type))
                .ReturnsAsync(true);

            // Act & Assert
            Assert.ThrowsAsync<ValidationException>(
                async () => await _categoryService.CreateCategoryAsync(
                    userId,
                    familyId,
                    inputModel));

            _categoryRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<Category>()),
                Times.Never);

            _unitOfWorkMock.Verify(
                x => x.CompleteAsync(),
                Times.Never);
        }

    }
}
