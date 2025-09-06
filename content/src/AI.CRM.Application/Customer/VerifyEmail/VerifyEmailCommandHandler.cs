using AI.CRM.Application.Exceptions;
using AI.CRM.Domain.Members;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace AI.CRM.Application.Member.VerifyEmail;

public sealed class VerifyEmailCommandHandler : IConsumer<VerifyEmailCommand>
{
    private readonly IMemberRepository _MemberRespository;
    private readonly ILogger<VerifyEmailCommandHandler> _logger;

    public VerifyEmailCommandHandler(IMemberRepository MemberRespository, ILogger<VerifyEmailCommandHandler> logger)
    {
        _MemberRespository = MemberRespository;
        _logger = logger;
    }


    public async Task Consume(ConsumeContext<VerifyEmailCommand> command)
    {
        var MemberId = command.Message.MemberId;
        var Member = await _MemberRespository.GetAsync(MemberId, command.CancellationToken);

        if (Member == null)
        {
            throw new MemberNotFoundApplicationException(MemberId);
        }

        if (Member.IsEmailVerified)
        {
            throw new EmailAlreadyVerifiedApplicationException(Member.Email.Value);
        }

        Member.VerifyEmailAddress();

        _logger.LogInformation("Email address for Member '{email}' has been verified", MemberId);

    }

}
