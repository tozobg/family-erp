using FERP.Core.DTOs.Input;
using FERP.Core.DTOs.Output;
using FERP.Core.Interfaces;
using FERP.Core.Services;
using FERP.Models;
using FERP.Models.Enums;
using Moq;
using System.ComponentModel.DataAnnotations;

namespace FERP.ServicesTests.Services
{
    [TestFixture]
    public class TransactionServiceTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock = null!;
        private Mock<IFamilyService> _familyServiceMock = null!;
        private Mock<IFamilyMemberRepository> _familyMemberRepositoryMock = null!;
        private Mock<ITransactionRepository> _transactionRepositoryMock = null!;
        private Mock<IFinancialAccountRepository> _financialAccountRepositoryMock = null!;
        private Mock<ICategoryRepository> _categoryRepositoryMock = null!;
        private TransactionService _transactionService = null!;

        [SetUp]
        public void SetUp()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _familyServiceMock = new Mock<IFamilyService>();
            _familyMemberRepositoryMock = new Mock<IFamilyMemberRepository>();
            _transactionRepositoryMock = new Mock<ITransactionRepository>();
            _financialAccountRepositoryMock = new Mock<IFinancialAccountRepository>();
            _categoryRepositoryMock = new Mock<ICategoryRepository>();

            _unitOfWorkMock
                .Setup(x => x.FamilyMembers)
                .Returns(_familyMemberRepositoryMock.Object);

            _unitOfWorkMock
                .Setup(x => x.Transactions)
                .Returns(_transactionRepositoryMock.Object);

            _unitOfWorkMock
                .Setup(x => x.FinancialAccounts)
                .Returns(_financialAccountRepositoryMock.Object);

            _unitOfWorkMock
                .Setup(x => x.Categories)
                .Returns(_categoryRepositoryMock.Object);

            _transactionService = new TransactionService(
                _unitOfWorkMock.Object,
                _familyServiceMock.Object);
        }

        [Test]
        public void GetFamilyTransactionsAsync_WhenUserIsNotFamilyMember_ThrowsUnauthorizedAccessException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();

            _familyMemberRepositoryMock
                .Setup(x => x.GetByUserAndFamilyAsync(userId, familyId))
                .ReturnsAsync((FamilyMember?)null);

            // Act & Assert
            Assert.ThrowsAsync<UnauthorizedAccessException>(
                () => _transactionService.GetFamilyTransactionsAsync(
                    userId, familyId, null, null, 1, 10));

            _familyMemberRepositoryMock.Verify(
                x => x.GetByUserAndFamilyAsync(userId, familyId),
                Times.Once);

            _unitOfWorkMock.Verify(
                x => x.Transactions,
                Times.Never);
        }

        [Test]
        public async Task GetFamilyTransactionsAsync_WhenUserIsFamilyMember_ReturnsMappedTransactions()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();
            var memberId = Guid.NewGuid();

            var familyMember = new FamilyMember
            {
                Id = memberId,
                FamilyId = familyId,
                IsFamilyAdmin = true,
                MemberType = FamilyMemberType.Adult
            };

            var transactions = new List<Transaction>
            {
                new Transaction
                {
                    Id = Guid.NewGuid(),
                    Amount = 150,
                    Type = TransactionType.Income,
                    Description = "Salary",
                    TransactionDate = DateTime.Today,
                    FinancialAccount = new FinancialAccount { Name = "Personal Account" },
                    Category = new Category { Name = "Salary" },
                    PerformedByFamilyMember = new FamilyMember
                    {
                        User = new ApplicationUser { UserName = "test-user" }
                    }
                }
            };

            var pagedResult = new PagedResultDto<Transaction>
            {
                Items = transactions,
                CurrentPage = 1,
                PageSize = 10,
                TotalCount = 1
            };

            _familyMemberRepositoryMock
                .Setup(x => x.GetByUserAndFamilyAsync(userId, familyId))
                .ReturnsAsync(familyMember);

            _transactionRepositoryMock
                .Setup(x => x.GetVisibleTransactionsAsync(
                    familyId,
                    memberId,
                    true,
                    FamilyMemberType.Adult,
                    null,
                    null,
                    1,
                    10))
                .ReturnsAsync(pagedResult);

            // Act
            var result = await _transactionService.GetFamilyTransactionsAsync(
                userId, familyId, null, null, 1, 10);

            // Assert
            Assert.That(result.Items.Count(), Is.EqualTo(1));
            Assert.That(result.TotalCount, Is.EqualTo(1));

            var item = result.Items.First();

            Assert.That(item.Amount, Is.EqualTo(150));
            Assert.That(item.Description, Is.EqualTo("Salary"));
            Assert.That(item.AccountName, Is.EqualTo("Personal Account"));
            Assert.That(item.CategoryName, Is.EqualTo("Salary"));
            Assert.That(item.PerformedByName, Is.EqualTo("test-user"));

            _transactionRepositoryMock.Verify(
                x => x.GetVisibleTransactionsAsync(
                    familyId, memberId, true, FamilyMemberType.Adult,
                    null, null, 1, 10),
                Times.Once);
        }

        [Test]
        public async Task GetFamilyTransactionsAsync_WhenPaginationIsInvalid_UsesDefaultValues()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();
            var memberId = Guid.NewGuid();

            var familyMember = new FamilyMember
            {
                Id = memberId,
                FamilyId = familyId,
                IsFamilyAdmin = true,
                MemberType = FamilyMemberType.Adult
            };

            _familyMemberRepositoryMock
                .Setup(x => x.GetByUserAndFamilyAsync(userId, familyId))
                .ReturnsAsync(familyMember);

            _transactionRepositoryMock
                .Setup(x => x.GetVisibleTransactionsAsync(
                    familyId, memberId, true, FamilyMemberType.Adult,
                    null, null, 1, 10))
                .ReturnsAsync(new PagedResultDto<Transaction>
                {
                    Items = new List<Transaction>(),
                    CurrentPage = 1,
                    PageSize = 10,
                    TotalCount = 0
                });

            // Act
            await _transactionService.GetFamilyTransactionsAsync(
                userId, familyId, null, null, 0, 150);

            // Assert
            _transactionRepositoryMock.Verify(
                x => x.GetVisibleTransactionsAsync(
                    familyId, memberId, true, FamilyMemberType.Adult,
                    null, null, 1, 10),
                Times.Once);
        }

        [Test]
        public void CreateTransactionAsync_WhenUserIsNotActiveMember_ThrowsUnauthorizedAccessException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();

            var inputModel = new CreateTransactionDto
            {
                FinancialAccountId = Guid.NewGuid(),
                CategoryId = Guid.NewGuid(),
                Type = TransactionType.Expense,
                Amount = 50,
                Description = "Test transaction",
                TransactionDate = DateTime.Today
            };

            _familyServiceMock
                .Setup(x => x.IsUserActiveMemberAsync(userId, familyId))
                .ReturnsAsync(false);

            // Act & Assert
            Assert.ThrowsAsync<UnauthorizedAccessException>(
                () => _transactionService.CreateTransactionAsync(
                    userId, familyId, inputModel));

            // Assert
            _familyServiceMock.Verify(
                x => x.IsUserActiveMemberAsync(userId, familyId),
                Times.Once);

            _familyMemberRepositoryMock.Verify(
                x => x.GetByUserAndFamilyAsync(userId, familyId),
                Times.Never);

            _transactionRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<Transaction>()),
                Times.Never);

            _unitOfWorkMock.Verify(
                x => x.CompleteAsync(),
                Times.Never);
        }

        [Test]
        public void CreateTransactionAsync_WhenFinancialAccountIdIsEmpty_ThrowsValidationException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();

            var inputModel = new CreateTransactionDto
            {
                FinancialAccountId = Guid.Empty,
                CategoryId = Guid.NewGuid(),
                Type = TransactionType.Expense,
                Amount = 50,
                Description = "Test transaction",
                TransactionDate = DateTime.Today
            };

            _familyServiceMock
                .Setup(x => x.IsUserActiveMemberAsync(userId, familyId))
                .ReturnsAsync(true);

            // Act & Assert
            Assert.ThrowsAsync<ValidationException>(
                () => _transactionService.CreateTransactionAsync(
                    userId, familyId, inputModel));

            // Assert
            _familyMemberRepositoryMock.Verify(
                x => x.GetByUserAndFamilyAsync(userId, familyId),
                Times.Never);

            _transactionRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<Transaction>()),
                Times.Never);

            _unitOfWorkMock.Verify(
                x => x.CompleteAsync(),
                Times.Never);
        }

        [Test]
        public void CreateTransactionAsync_WhenTransactionTypeIsInvalid_ThrowsValidationException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();

            var inputModel = new CreateTransactionDto
            {
                FinancialAccountId = Guid.NewGuid(),
                CategoryId = Guid.NewGuid(),
                Type = (TransactionType)999,
                Amount = 50,
                Description = "Test transaction",
                TransactionDate = DateTime.Today
            };

            _familyServiceMock
                .Setup(x => x.IsUserActiveMemberAsync(userId, familyId))
                .ReturnsAsync(true);

            // Act & Assert
            Assert.ThrowsAsync<ValidationException>(
                () => _transactionService.CreateTransactionAsync(
                    userId, familyId, inputModel));

            // Assert
            _familyMemberRepositoryMock.Verify(
                x => x.GetByUserAndFamilyAsync(userId, familyId),
                Times.Never);

            _transactionRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<Transaction>()),
                Times.Never);

            _unitOfWorkMock.Verify(
                x => x.CompleteAsync(),
                Times.Never);
        }

        [Test]
        public void CreateTransactionAsync_WhenAmountIsZero_ThrowsValidationException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();

            var inputModel = new CreateTransactionDto
            {
                FinancialAccountId = Guid.NewGuid(),
                CategoryId = Guid.NewGuid(),
                Type = TransactionType.Expense,
                Amount = 0,
                Description = "Test transaction",
                TransactionDate = DateTime.Today
            };

            _familyServiceMock
                .Setup(x => x.IsUserActiveMemberAsync(userId, familyId))
                .ReturnsAsync(true);

            // Act & Assert
            Assert.ThrowsAsync<ValidationException>(
                () => _transactionService.CreateTransactionAsync(
                    userId, familyId, inputModel));

            // Assert
            _familyMemberRepositoryMock.Verify(
                x => x.GetByUserAndFamilyAsync(userId, familyId),
                Times.Never);

            _transactionRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<Transaction>()),
                Times.Never);

            _unitOfWorkMock.Verify(
                x => x.CompleteAsync(),
                Times.Never);
        }

        [Test]
        public void CreateTransactionAsync_WhenAccountDoesNotExist_ThrowsValidationException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();
            var memberId = Guid.NewGuid();
            var accountId = Guid.NewGuid();

            var inputModel = new CreateTransactionDto
            {
                FinancialAccountId = accountId,
                CategoryId = Guid.NewGuid(),
                Type = TransactionType.Expense,
                Amount = 50,
                Description = "Test transaction",
                TransactionDate = DateTime.Today
            };

            var familyMember = new FamilyMember
            {
                Id = memberId,
                FamilyId = familyId,
                IsFamilyAdmin = true,
                MemberType = FamilyMemberType.Adult
            };

            _familyServiceMock
                .Setup(x => x.IsUserActiveMemberAsync(userId, familyId))
                .ReturnsAsync(true);

            _familyMemberRepositoryMock
                .Setup(x => x.GetByUserAndFamilyAsync(userId, familyId))
                .ReturnsAsync(familyMember);

            _financialAccountRepositoryMock
                .Setup(x => x.GetByIdAndFamilyIdAsync(accountId, familyId))
                .ReturnsAsync((FinancialAccount?)null);

            // Act & Assert
            Assert.ThrowsAsync<ValidationException>(
                () => _transactionService.CreateTransactionAsync(
                    userId, familyId, inputModel));

            // Assert
            _financialAccountRepositoryMock.Verify(
                x => x.GetByIdAndFamilyIdAsync(accountId, familyId),
                Times.Once);

            _transactionRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<Transaction>()),
                Times.Never);

            _unitOfWorkMock.Verify(
                x => x.CompleteAsync(),
                Times.Never);
        }

        [Test]
        public void CreateTransactionAsync_WhenAccountIsInactive_ThrowsValidationException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();
            var memberId = Guid.NewGuid();
            var accountId = Guid.NewGuid();

            var inputModel = new CreateTransactionDto
            {
                FinancialAccountId = accountId,
                CategoryId = Guid.NewGuid(),
                Type = TransactionType.Expense,
                Amount = 50,
                Description = "Test transaction",
                TransactionDate = DateTime.Today
            };

            var familyMember = new FamilyMember
            {
                Id = memberId,
                FamilyId = familyId,
                IsFamilyAdmin = true,
                MemberType = FamilyMemberType.Adult
            };

            _familyServiceMock
                .Setup(x => x.IsUserActiveMemberAsync(userId, familyId))
                .ReturnsAsync(true);

            _familyMemberRepositoryMock
                .Setup(x => x.GetByUserAndFamilyAsync(userId, familyId))
                .ReturnsAsync(familyMember);

            _financialAccountRepositoryMock
                .Setup(x => x.GetByIdAndFamilyIdAsync(accountId, familyId))
                .ReturnsAsync(new FinancialAccount
                {
                    Id = accountId,
                    Name = "Inactive Account",
                    IsActive = false
                });

            // Act & Assert
            Assert.ThrowsAsync<ValidationException>(
                () => _transactionService.CreateTransactionAsync(
                    userId, familyId, inputModel));

            // Assert
            _financialAccountRepositoryMock.Verify(
                x => x.GetByIdAndFamilyIdAsync(accountId, familyId),
                Times.Once);

            _transactionRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<Transaction>()),
                Times.Never);

            _unitOfWorkMock.Verify(
                x => x.CompleteAsync(),
                Times.Never);
        }

        [Test]
        public void CreateTransactionAsync_WhenCategoryDoesNotExist_ThrowsValidationException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();
            var memberId = Guid.NewGuid();
            var accountId = Guid.NewGuid();
            var categoryId = Guid.NewGuid();

            var inputModel = new CreateTransactionDto
            {
                FinancialAccountId = accountId,
                CategoryId = categoryId,
                Type = TransactionType.Expense,
                Amount = 50,
                Description = "Test transaction",
                TransactionDate = DateTime.Today
            };

            var familyMember = new FamilyMember
            {
                Id = memberId,
                FamilyId = familyId,
                IsFamilyAdmin = true,
                MemberType = FamilyMemberType.Adult
            };

            var account = new FinancialAccount
            {
                Id = accountId,
                Name = "Personal Account",
                IsActive = true
            };

            _familyServiceMock
                .Setup(x => x.IsUserActiveMemberAsync(userId, familyId))
                .ReturnsAsync(true);

            _familyMemberRepositoryMock
                .Setup(x => x.GetByUserAndFamilyAsync(userId, familyId))
                .ReturnsAsync(familyMember);

            _financialAccountRepositoryMock
                .Setup(x => x.GetByIdAndFamilyIdAsync(accountId, familyId))
                .ReturnsAsync(account);

            _categoryRepositoryMock
                .Setup(x => x.GetByIdAndFamilyIdAsync(categoryId, familyId))
                .ReturnsAsync((Category?)null);

            // Act & Assert
            Assert.ThrowsAsync<ValidationException>(
                () => _transactionService.CreateTransactionAsync(
                    userId, familyId, inputModel));

            // Assert
            _categoryRepositoryMock.Verify(
                x => x.GetByIdAndFamilyIdAsync(categoryId, familyId),
                Times.Once);

            _transactionRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<Transaction>()),
                Times.Never);

            _unitOfWorkMock.Verify(
                x => x.CompleteAsync(),
                Times.Never);
        }



        [Test]
        public void CreateTransactionAsync_WhenCategoryIsInactive_ThrowsValidationException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();
            var memberId = Guid.NewGuid();
            var accountId = Guid.NewGuid();
            var categoryId = Guid.NewGuid();

            var inputModel = new CreateTransactionDto
            {
                FinancialAccountId = accountId,
                CategoryId = categoryId,
                Type = TransactionType.Expense,
                Amount = 50,
                Description = "Test transaction",
                TransactionDate = DateTime.Today
            };

            var familyMember = new FamilyMember
            {
                Id = memberId,
                FamilyId = familyId,
                IsFamilyAdmin = true,
                MemberType = FamilyMemberType.Adult
            };

            var account = new FinancialAccount
            {
                Id = accountId,
                Name = "Personal Account",
                IsActive = true
            };

            _familyServiceMock
                .Setup(x => x.IsUserActiveMemberAsync(userId, familyId))
                .ReturnsAsync(true);

            _familyMemberRepositoryMock
                .Setup(x => x.GetByUserAndFamilyAsync(userId, familyId))
                .ReturnsAsync(familyMember);

            _financialAccountRepositoryMock
                .Setup(x => x.GetByIdAndFamilyIdAsync(accountId, familyId))
                .ReturnsAsync(account);

            _categoryRepositoryMock
                .Setup(x => x.GetByIdAndFamilyIdAsync(categoryId, familyId))
                .ReturnsAsync(new Category
                {
                    Id = categoryId,
                    Name = "Inactive Category",
                    Type = TransactionType.Expense,
                    IsActive = false
                });

            // Act & Assert
            Assert.ThrowsAsync<ValidationException>(
                () => _transactionService.CreateTransactionAsync(
                    userId, familyId, inputModel));

            // Assert
            _categoryRepositoryMock.Verify(
                x => x.GetByIdAndFamilyIdAsync(categoryId, familyId),
                Times.Once);

            _transactionRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<Transaction>()),
                Times.Never);

            _unitOfWorkMock.Verify(
                x => x.CompleteAsync(),
                Times.Never);
        }

        [Test]
        public void CreateTransactionAsync_WhenCategoryTypeDoesNotMatch_ThrowsValidationException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();
            var memberId = Guid.NewGuid();
            var accountId = Guid.NewGuid();
            var categoryId = Guid.NewGuid();

            var inputModel = new CreateTransactionDto
            {
                FinancialAccountId = accountId,
                CategoryId = categoryId,
                Type = TransactionType.Expense,
                Amount = 50,
                Description = "Test transaction",
                TransactionDate = DateTime.Today
            };

            var familyMember = new FamilyMember
            {
                Id = memberId,
                FamilyId = familyId,
                IsFamilyAdmin = true,
                MemberType = FamilyMemberType.Adult
            };

            var account = new FinancialAccount
            {
                Id = accountId,
                Name = "Personal Account",
                IsActive = true
            };

            _familyServiceMock
                .Setup(x => x.IsUserActiveMemberAsync(userId, familyId))
                .ReturnsAsync(true);

            _familyMemberRepositoryMock
                .Setup(x => x.GetByUserAndFamilyAsync(userId, familyId))
                .ReturnsAsync(familyMember);

            _financialAccountRepositoryMock
                .Setup(x => x.GetByIdAndFamilyIdAsync(accountId, familyId))
                .ReturnsAsync(account);

            _categoryRepositoryMock
                .Setup(x => x.GetByIdAndFamilyIdAsync(categoryId, familyId))
                .ReturnsAsync(new Category
                {
                    Id = categoryId,
                    Name = "Income Category",
                    Type = TransactionType.Income,
                    IsActive = true
                });

            // Act & Assert
            Assert.ThrowsAsync<ValidationException>(
                () => _transactionService.CreateTransactionAsync(
                    userId, familyId, inputModel));

            // Assert
            _categoryRepositoryMock.Verify(
                x => x.GetByIdAndFamilyIdAsync(categoryId, familyId),
                Times.Once);

            _transactionRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<Transaction>()),
                Times.Never);

            _unitOfWorkMock.Verify(
                x => x.CompleteAsync(),
                Times.Never);
        }

        [Test]
        public async Task CreateTransactionAsync_WhenInputIsValid_CreatesTransactionAndReturnsDto()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();
            var memberId = Guid.NewGuid();
            var accountId = Guid.NewGuid();
            var categoryId = Guid.NewGuid();
            var transactionId = Guid.NewGuid();
            var transactionDate = DateTime.Today;

            var inputModel = new CreateTransactionDto
            {
                FinancialAccountId = accountId,
                CategoryId = categoryId,
                Type = TransactionType.Expense,
                Amount = 75,
                Description = "  Groceries  ",
                TransactionDate = transactionDate
            };

            var familyMember = new FamilyMember
            {
                Id = memberId,
                FamilyId = familyId,
                IsFamilyAdmin = true,
                MemberType = FamilyMemberType.Adult,
                User = new ApplicationUser { UserName = "test-user" }
            };

            var account = new FinancialAccount
            {
                Id = accountId,
                Name = "Personal Account",
                IsActive = true
            };

            var category = new Category
            {
                Id = categoryId,
                Name = "Food",
                Type = TransactionType.Expense,
                IsActive = true
            };

            _familyServiceMock
                .Setup(x => x.IsUserActiveMemberAsync(userId, familyId))
                .ReturnsAsync(true);

            _familyMemberRepositoryMock
                .Setup(x => x.GetByUserAndFamilyAsync(userId, familyId))
                .ReturnsAsync(familyMember);

            _financialAccountRepositoryMock
                .Setup(x => x.GetByIdAndFamilyIdAsync(accountId, familyId))
                .ReturnsAsync(account);

            _categoryRepositoryMock
                .Setup(x => x.GetByIdAndFamilyIdAsync(categoryId, familyId))
                .ReturnsAsync(category);

            _transactionRepositoryMock
                .Setup(x => x.AddAsync(It.IsAny<Transaction>()))
                .Callback<Transaction>(transaction => transaction.Id = transactionId)
                .Returns(Task.CompletedTask);

            // Act
            var result = await _transactionService.CreateTransactionAsync(
                userId, familyId, inputModel);

            // Assert
            Assert.That(result.Id, Is.EqualTo(transactionId));
            Assert.That(result.AccountName, Is.EqualTo("Personal Account"));
            Assert.That(result.CategoryName, Is.EqualTo("Food"));
            Assert.That(result.PerformedByName, Is.EqualTo("test-user"));
            Assert.That(result.Type, Is.EqualTo(TransactionType.Expense));
            Assert.That(result.Amount, Is.EqualTo(75));
            Assert.That(result.Description, Is.EqualTo("Groceries"));
            Assert.That(result.TransactionDate, Is.EqualTo(transactionDate));

            _transactionRepositoryMock.Verify(
                x => x.AddAsync(It.Is<Transaction>(transaction =>
                    transaction.FinancialAccountId == accountId &&
                    transaction.PerformedByFamilyMemberId == memberId &&
                    transaction.CategoryId == categoryId &&
                    transaction.Type == TransactionType.Expense &&
                    transaction.Amount == 75 &&
                    transaction.Description == "Groceries" &&
                    transaction.TransactionDate == transactionDate)),
                Times.Once);

            _unitOfWorkMock.Verify(
                x => x.CompleteAsync(),
                Times.Once);
        }

    }
}