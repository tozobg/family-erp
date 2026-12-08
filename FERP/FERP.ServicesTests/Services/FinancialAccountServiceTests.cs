using FERP.Core.DTOs.Input;
using FERP.Core.Interfaces;
using FERP.Core.Services;
using FERP.Models;
using Moq;
using System.ComponentModel.DataAnnotations;

namespace FERP.ServicesTests.Services
{
    [TestFixture]
    public class FinancialAccountServiceTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock = null!;
        private Mock<IFinancialAccountRepository> _accountRepositoryMock = null!;
        private Mock<IFamilyService> _familyServiceMock = null!;
        private Mock<IRepository<FamilySettings>> _familySettingsRepositoryMock = null!;

        private FinancialAccountService _accountService = null!;

        private Mock<IFamilyMemberRepository> _familyMemberRepositoryMock = null!;

        [SetUp]
        public void SetUp()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _familyMemberRepositoryMock = new Mock<IFamilyMemberRepository>();
            _accountRepositoryMock = new Mock<IFinancialAccountRepository>();
            _familySettingsRepositoryMock = new Mock<IRepository<FamilySettings>>();
            _familyServiceMock = new Mock<IFamilyService>();

            _unitOfWorkMock
                .Setup(x => x.FamilyMembers)
                .Returns(_familyMemberRepositoryMock.Object);

            _unitOfWorkMock
                .Setup(x => x.FinancialAccounts)
                .Returns(_accountRepositoryMock.Object);

            _unitOfWorkMock
                .Setup(x => x.FamilySettings)
                .Returns(_familySettingsRepositoryMock.Object);

            _accountService = new FinancialAccountService(
                _unitOfWorkMock.Object,
                _familyServiceMock.Object);
        }

        [Test]
        public void GetFamilyAccountsAsync_WhenUserIsNotActiveMember_ThrowsUnauthorizedAccessException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();

            _familyServiceMock
                .Setup(x => x.IsUserActiveMemberAsync(userId, familyId))
                .ReturnsAsync(false);

            // Act & Assert
            Assert.ThrowsAsync<UnauthorizedAccessException>(
                async () => await _accountService.GetFamilyAccountsAsync(
                    userId,
                    familyId));

            _accountRepositoryMock.Verify(
                x => x.GetByFamilyIdAsync(It.IsAny<Guid>()),
                Times.Never);
        }

        [Test]
        public async Task GetFamilyAccountsAsync_WhenUserIsActiveMember_ReturnsAccounts()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();

            var accounts = new List<FinancialAccount>
            {
                new()
                {
                    Name = "Cash",
                    Description = "Cash savings",
                    IsActive = true
                },
                new()
                {
                    Name = "Bank",
                    Description = "Main bank account",
                    IsActive = false
                }
            };

            _familyServiceMock
                .Setup(x => x.IsUserActiveMemberAsync(userId, familyId))
                .ReturnsAsync(true);

            _accountRepositoryMock
                .Setup(x => x.GetByFamilyIdAsync(familyId))
                .ReturnsAsync(accounts);

            // Act
            var result = (await _accountService.GetFamilyAccountsAsync(
                userId,
                familyId)).ToList();

            // Assert
            Assert.That(result, Has.Count.EqualTo(2));

            Assert.That(result[0].Name, Is.EqualTo("Cash"));
            Assert.That(result[0].Description, Is.EqualTo("Cash savings"));
            Assert.That(result[0].IsActive, Is.True);

            Assert.That(result[1].Name, Is.EqualTo("Bank"));
            Assert.That(result[1].Description, Is.EqualTo("Main bank account"));
            Assert.That(result[1].IsActive, Is.False);

            _accountRepositoryMock.Verify(
                x => x.GetByFamilyIdAsync(familyId),
                Times.Once);
        }

        [Test]
        public void CreateAccountAsync_WhenUserIsNotFamilyMember_ThrowsUnauthorizedAccessException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();

            var inputModel = new CreateFinancialAccountDto
            {
                Name = "Savings",
                Description = "Personal savings"
            };

            _familyMemberRepositoryMock
                .Setup(x => x.GetByUserAndFamilyAsync(userId, familyId))
                .ReturnsAsync((FamilyMember?)null);

            // Act & Assert
            Assert.ThrowsAsync<UnauthorizedAccessException>(
                async () => await _accountService.CreateAccountAsync(
                    userId,
                    familyId,
                    inputModel));

            _accountRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<FinancialAccount>()),
                Times.Never);

            _unitOfWorkMock.Verify(
                x => x.CompleteAsync(),
                Times.Never);
        }

        [Test]
        public async Task CreateAccountAsync_WhenInputIsValid_CreatesAccount()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();

            var familyMember = new FamilyMember
            {
                Id = Guid.NewGuid()
            };

            var inputModel = new CreateFinancialAccountDto
            {
                Name = "Savings",
                Description = "Personal savings"
            };

            _familyMemberRepositoryMock
                .Setup(x => x.GetByUserAndFamilyAsync(userId, familyId))
                .ReturnsAsync(familyMember);

            // Act
            await _accountService.CreateAccountAsync(userId, familyId, inputModel);

            // Assert
            _accountRepositoryMock.Verify(
                x => x.AddAsync(It.Is<FinancialAccount>(account =>
                    account.FamilyMemberId == familyMember.Id &&
                    account.Name == inputModel.Name &&
                    account.Description == inputModel.Description)),
                Times.Once);

            _unitOfWorkMock.Verify(
                x => x.CompleteAsync(),
                Times.Once);
        }

        [Test]
        public void CreateAccountAsync_WhenNameIsTooShort_ThrowsValidationException()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();

            var inputModel = new CreateFinancialAccountDto
            {
                Name = "AB"
            };

            // Act & Assert
            Assert.ThrowsAsync<ValidationException>(
                async () => await _accountService.CreateAccountAsync(
                    userId,
                    familyId,
                    inputModel));

            _familyMemberRepositoryMock.Verify(
                x => x.GetByUserAndFamilyAsync(
                    It.IsAny<Guid>(),
                    It.IsAny<Guid>()),
                Times.Never);

            _accountRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<FinancialAccount>()),
                Times.Never);
        }
    }
}
