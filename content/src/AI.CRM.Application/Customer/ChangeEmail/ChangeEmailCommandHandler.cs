using AI.CRM.Application.Exceptions;
using AI.CRM.Domain.Members;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace AI.CRM.Application.Member.ChangeEmail;

public sealed class ChangeEmailCommandHandler : IConsumer<ChangeEmailCommand>
{
    private readonly IMemberRepository _MemberRespository;
    private readonly ILogger<ChangeEmailCommandHandler> _logger;

    public ChangeEmailCommandHandler(IMemberRepository MemberRespository, ILogger<ChangeEmailCommandHandler> logger)
    {
        _MemberRespository = MemberRespository;
        _logger = logger;
    }


    public async Task Consume(ConsumeContext<ChangeEmailCommand> command)
    {
        var (oldEmail, newEmail) = command.Message;
        var Member = await _MemberRespository.GetAsync(command.Message.MemberId, command.CancellationToken);

        if (Member == null)
        {
            throw new MemberNotFoundApplicationException(command.Message.MemberId);
        }

        Member.ChangeEmail(new Email(newEmail));

        _logger.LogInformation("Email address for Member '{oldEmail}' changed to '{newEmail}'.", oldEmail, newEmail);

    }

}
