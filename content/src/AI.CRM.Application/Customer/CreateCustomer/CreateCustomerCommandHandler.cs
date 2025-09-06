using AI.CRM.Domain.Members;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace AI.CRM.Application.Member.CreateMember;

public sealed class CreateMemberCommandHandler : IConsumer<CreateMemberCommand>
{
    private readonly IMemberRepository _MemberRespository;
    private readonly ILogger<CreateMemberCommandHandler> _logger;

    public CreateMemberCommandHandler(IMemberRepository MemberRespository, ILogger<CreateMemberCommandHandler> logger)
    {
        _MemberRespository = MemberRespository;
        _logger = logger;
    }


    public async Task Consume(ConsumeContext<CreateMemberCommand> command)
    {
        var (fullName, birthDate, email, street, houseNumber, flatNumber, country, postalCode) = command.Message;

        var Member = Domain.Members.Member.CreateMember(
            new MemberId(Guid.NewGuid()),
            new FullName(fullName),
            new Age(birthDate),
            new Email(email),
            new Address(street, houseNumber, flatNumber, country, postalCode));

        await _MemberRespository.AddAsync(Member, command.CancellationToken);

        await command.RespondAsync<CreateMemberCommandResponse>(new CreateMemberCommandResponse(Member.MemberId.Value));

        _logger.LogInformation("Created a Member: {FullName}, {Email}", command.Message.FullName, command.Message.Email);
    }

}

