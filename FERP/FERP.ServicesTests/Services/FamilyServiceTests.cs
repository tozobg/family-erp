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
    public class FamilyServiceTests
    {
        private Mock<IUnitOfWork> _unitOfWorkMock = null!;
        private Mock<IFamilyRepository> _familyRepositoryMock = null!;
        private Mock<IFamilyMemberRepository> _familyMemberRepositoryMock = null!;
        private Mock<IFinancialAccountRepository> _accountRepositoryMock = null!;
        private Mock<IRepository<FamilySettings>> _familySettingsRepositoryMock = null!;
        private FamilyService _familyService = null!;

        [SetUp]
        public void SetUp()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _familyRepositoryMock = new Mock<IFamilyRepository>();
            _familyMemberRepositoryMock = new Mock<IFamilyMemberRepository>();
            _accountRepositoryMock = new Mock<IFinancialAccountRepository>();
            _familySettingsRepositoryMock = new Mock<IRepository<FamilySettings>>();

            _unitOfWorkMock
                .Setup(x => x.Families)
                .Returns(_familyRepositoryMock.Object);

            _unitOfWorkMock
                .Setup(x => x.FamilyMembers)
                .Returns(_familyMemberRepositoryMock.Object);

            _unitOfWorkMock
                .Setup(x => x.FinancialAccounts)
                .Returns(_accountRepositoryMock.Object);

            _unitOfWorkMock
                .Setup(x => x.FamilySettings)
                .Returns(_familySettingsRepositoryMock.Object);

            _familyService = new FamilyService(_unitOfWorkMock.Object);
        }

        [Test]
        public async Task IsUserActiveMemberAsync_WhenFamilyExistsForUser_ReturnsTrue()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();

            var families = new List<Family>
            {
                new() { Id = familyId }
            };

            _familyRepositoryMock
                .Setup(x => x.GetByUserIdAsync(userId))
                .ReturnsAsync(families);

            // Act
            var result = await _familyService.IsUserActiveMemberAsync(
                userId,
                familyId);

            // Assert
            Assert.That(result, Is.True);

            _familyRepositoryMock.Verify(
                x => x.GetByUserIdAsync(userId),
                Times.Once);
        }

        [Test]
        public async Task IsUserActiveMemberAsync_WhenFamilyDoesNotExistForUser_ReturnsFalse()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();

            var families = new List<Family>
            {
                new() { Id = Guid.NewGuid() }
            };

            _familyRepositoryMock
                .Setup(x => x.GetByUserIdAsync(userId))
                .ReturnsAsync(families);

            // Act
            var result = await _familyService.IsUserActiveMemberAsync(
                userId,
                familyId);

            // Assert
            Assert.That(result, Is.False);

            _familyRepositoryMock.Verify(
                x => x.GetByUserIdAsync(userId),
                Times.Once);
        }

        [Test]
        public async Task GetUserFamiliesAsync_WhenUserHasFamilies_ReturnsFamilyDtos()
        {
            // Arrange
            var userId = Guid.NewGuid();

            var families = new List<Family>
            {
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Smith Family",
                    Description = "Our home"
                },
                new()
                {
                    Id = Guid.NewGuid(),
                    Name = "Johnson Family",
                    Description = "Extended family"
                }
            };

            _familyRepositoryMock
                .Setup(x => x.GetByUserIdAsync(userId))
                .ReturnsAsync(families);

            // Act
            var result = (await _familyService.GetUserFamiliesAsync(userId)).ToList();

            // Assert
            Assert.That(result, Has.Count.EqualTo(2));

            Assert.That(result[0].Id, Is.EqualTo(families[0].Id));
            Assert.That(result[0].Name, Is.EqualTo("Smith Family"));
            Assert.That(result[0].Description, Is.EqualTo("Our home"));

            Assert.That(result[1].Id, Is.EqualTo(families[1].Id));
            Assert.That(result[1].Name, Is.EqualTo("Johnson Family"));
            Assert.That(result[1].Description, Is.EqualTo("Extended family"));

            _familyRepositoryMock.Verify(
                x => x.GetByUserIdAsync(userId),
                Times.Once);
        }

        [Test]
        public async Task IsFamilyAdminAsync_WhenUserIsFamilyAdmin_ReturnsTrue()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();

            var familyMember = new FamilyMember
            {
                IsFamilyAdmin = true
            };

            _familyMemberRepositoryMock
                .Setup(x => x.GetByUserAndFamilyAsync(userId, familyId))
                .ReturnsAsync(familyMember);

            // Act
            var result = await _familyService.IsFamilyAdminAsync(userId, familyId);

            // Assert
            Assert.That(result, Is.True);

            _familyMemberRepositoryMock.Verify(
                x => x.GetByUserAndFamilyAsync(userId, familyId),
                Times.Once);
        }

        [Test]
        public async Task IsFamilyAdminAsync_WhenUserIsNotFamilyAdmin_ReturnsFalse()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();

            var familyMember = new FamilyMember
            {
                IsFamilyAdmin = false
            };

            _familyMemberRepositoryMock
                .Setup(x => x.GetByUserAndFamilyAsync(userId, familyId))
                .ReturnsAsync(familyMember);

            // Act
            var result = await _familyService.IsFamilyAdminAsync(userId, familyId);

            // Assert
            Assert.That(result, Is.False);

            _familyMemberRepositoryMock.Verify(
                x => x.GetByUserAndFamilyAsync(userId, familyId),
                Times.Once);
        }
        
        [Test]
        public async Task CreateFamilyAsync_WhenInputIsValid_CreatesFamilyWithInitialRecords()
        {
            // Arrange
            var userId = Guid.NewGuid();

            var inputModel = new CreateFamilyDto
            {
                Name = "Smith Family",
                Description = "Our family"
            };

            // Act
            var result = await _familyService.CreateFamilyAsync(userId, inputModel);

            // Assert
            Assert.That(result.Name, Is.EqualTo(inputModel.Name));
            Assert.That(result.Description, Is.EqualTo(inputModel.Description));
            Assert.That(result.JoinCode, Has.Length.EqualTo(10));

            _familyRepositoryMock.Verify(
                x => x.AddAsync(It.Is<Family>(family =>
                    family.Id == result.Id &&
                    family.Name == inputModel.Name)),
                Times.Once);

            _familyMemberRepositoryMock.Verify(
                x => x.AddAsync(It.Is<FamilyMember>(member =>
                    member.FamilyId == result.Id &&
                    member.UserId == userId &&
                    member.IsFamilyAdmin &&
                    member.IsActive &&
                    member.MemberType == FamilyMemberType.Adult &&
                    member.Status == FamilyMemberStatus.Active)),
                Times.Once);

            _accountRepositoryMock.Verify(
                x => x.AddAsync(It.Is<FinancialAccount>(account =>
                    account.Name == "Personal Account" &&
                    account.IsActive)),
                Times.Once);

            _familySettingsRepositoryMock.Verify(
                x => x.AddAsync(It.Is<FamilySettings>(settings =>
                    settings.FamilyId == result.Id &&
                    settings.CurrencyCode == "EUR")),
                Times.Once);

            _unitOfWorkMock.Verify(
                x => x.CompleteAsync(),
                Times.Once);
        }

        [Test]
        public void CreateFamilyAsync_WhenNameIsTooShort_ThrowsValidationException()
        {            
            // Arrange
            var userId = Guid.NewGuid();

            var dto = new CreateFamilyDto
            {
                Name = "AB",
                Description = "Test family"
            };

            // Act
            Assert.ThrowsAsync<ValidationException>(
                () => _familyService.CreateFamilyAsync(userId, dto));

            // Assert
            _familyRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<Family>()),
                Times.Never);

            _familyMemberRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<FamilyMember>()),
                Times.Never);

            _accountRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<FinancialAccount>()),
                Times.Never);

            _familySettingsRepositoryMock.Verify(
                x => x.AddAsync(It.IsAny<FamilySettings>()),
                Times.Never);

            _unitOfWorkMock.Verify(
                x => x.CompleteAsync(),
                Times.Never);
        }

        [Test]
        public async Task IsFamilyAdminAsync_WhenFamilyMemberDoesNotExist_ReturnsFalse()
        {
            // Arrange
            var userId = Guid.NewGuid();
            var familyId = Guid.NewGuid();

            _familyMemberRepositoryMock
                .Setup(x => x.GetByUserAndFamilyAsync(userId, familyId))
                .ReturnsAsync((FamilyMember?)null);

            // Act
            var result = await _familyService.IsFamilyAdminAsync(userId, familyId);

            // Assert
            Assert.That(result, Is.False);

            _familyMemberRepositoryMock.Verify(
                x => x.GetByUserAndFamilyAsync(userId, familyId),
                Times.Once);
        }

        [Test]
        public async Task GetUserFamiliesAsync_WhenUserHasNoFamilies_ReturnsEmptyCollection()
        {
            // Arrange
            var userId = Guid.NewGuid();

            _familyRepositoryMock
                .Setup(x => x.GetByUserIdAsync(userId))
                .ReturnsAsync(new List<Family>());

            // Act
            var result = await _familyService.GetUserFamiliesAsync(userId);

            // Assert
            Assert.That(result, Is.Not.Null);
            Assert.That(result, Is.Empty);

            _familyRepositoryMock.Verify(
                x => x.GetByUserIdAsync(userId),
                Times.Once);
        }
    }
}
