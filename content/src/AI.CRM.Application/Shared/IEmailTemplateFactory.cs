using AI.CRM.Domain.Enums;

namespace AI.CRM.Application.Shared
{
    public interface IEmailTemplateFactory
    {
        Task<string> GetTemplateAsync(EmailTemplateType templateType);
    }
}
