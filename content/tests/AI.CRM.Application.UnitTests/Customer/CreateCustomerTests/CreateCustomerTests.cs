using AI.CRM.Application.Member.CreateMember;
using AI.CRM.Domain.Members;
using AI.CRM.Infrastructure.Persistance.Configuration.Domain.Members;
using AI.CRM.Infrastructure.Persistance.MsSql;
using MassTransit;
using MassTransit.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;


namespace AI.CRM.Application.UnitTests.Member.CreateMemberTests
{
    public class CreateMemberTests
    {

        [Fact]
        public async Task Should_Create_Member()
        {
            var mockMemberRepository = new Mock<IMemberRepository>();
            await using var provider = new ServiceCollection()
            .AddMassTransitTestHarness(x =>
            {
                x.AddConsumer<CreateMemberCommandHandler>();

            })
            .AddScoped<IMemberRepository, MemberRepository>()
            .AddScoped(_ => mockMemberRepository.Object)
            //.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase("TestDatabase"))
            .BuildServiceProvider(true);

            var harness = provider.GetRequiredService<ITestHarness>();

            await harness.Start();
            var email = "me@somewhere.com";
            var command = new CreateMemberCommand("Mikoalj Jankowski", DateTime.Now.AddYears(-30), email, "Fifth Avenue", "10A", "1", "PL", "01-864");


            var client = harness.GetRequestClient<CreateMemberCommand>();
            var response = client.GetResponse<CreateMemberCommandResponse>(command);

            Assert.NotEqual(Guid.Empty, response.Result.Message.Id);
            Assert.True(await harness.Sent.Any<CreateMemberCommandResponse>());
            Assert.True(await harness.Consumed.Any<CreateMemberCommand>());
            mockMemberRepository.Verify(repo => repo.AddAsync(It.IsAny<Domain.Members.Member>(), It.IsAny<CancellationToken>()), Times.Exactly(1));

        }
    }
}
