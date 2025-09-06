using AI.CRM.Application.Member.ChangeEmail;
using AI.CRM.Application.Exceptions;
using AI.CRM.Domain.Members;
using MassTransit;
using Microsoft.Extensions.Logging;
using Moq;

namespace AI.CRM.Application.UnitTests.Member.ChangeEmailTests
{
    public class ChangeEmailCommandHandlerTests
    {
        private readonly Mock<IMemberRepository> _MemberRepositoryMock;
        private readonly Mock<ILogger<ChangeEmailCommandHandler>> _loggerMock;
        private readonly ChangeEmailCommandHandler _handler;

        public ChangeEmailCommandHandlerTests()
        {
            _MemberRepositoryMock = new Mock<IMemberRepository>();
            _loggerMock = new Mock<ILogger<ChangeEmailCommandHandler>>();
            _handler = new ChangeEmailCommandHandler(_MemberRepositoryMock.Object, _loggerMock.Object);
        }

        [Fact]
        public async Task Should_Change_Email_When_Member_Exists()
        {
            // Arrange
            var newEmail = "new@email.com";

            var Member = Domain.Members.Member.CreateMember(
                new MemberId(Guid.NewGuid()),
                new FullName("Mikolaj"),
                new Age(DateTime.Now.AddYears(-30)),
                new Email("email@email.com"),
                new Address("Fifth Avenue", "10A", "1", "PL", "10037"));



            _MemberRepositoryMock.Setup(repo => repo.GetAsync(Member.MemberId.Value, default))
                                   .ReturnsAsync(Member);

            var command = new ChangeEmailCommand(Member.MemberId.Value, newEmail);
            var consumeContextMock = Mock.Of<ConsumeContext<ChangeEmailCommand>>(c => c.Message == command);

            // Act
            await _handler.Consume(consumeContextMock);

            // Assert
            Assert.Equal(newEmail, Member.Email.Value);
            _MemberRepositoryMock.Verify(repo => repo.GetAsync(It.IsAny<Guid>(), default), Times.Exactly(1));
        }

        [Fact]
        public async Task Should_Throw_MemberNotFoundApplicationException_When_Member_Does_Not_Exist()
        {
            // Arrange
            var MemberId = Guid.NewGuid();
            var newEmail = "new@example.com";

            _MemberRepositoryMock.Setup(repo => repo.GetAsync(MemberId, default)).ReturnsAsync((AI.CRM.Domain.Members.Member?)null);

            var command = new ChangeEmailCommand(MemberId, newEmail);
            var consumeContextMock = Mock.Of<ConsumeContext<ChangeEmailCommand>>(c => c.Message == command);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<MemberNotFoundApplicationException>(() => _handler.Consume(consumeContextMock));
            _MemberRepositoryMock.Verify(repo => repo.GetAsync(It.IsAny<Guid>(), default), Times.Exactly(1));

        }
    }
}
