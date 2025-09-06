using AI.CRM.Application.Shared;
using AI.CRM.Domain.Enums;
using AI.CRM.Infrastructure.Exceptions;

namespace AI.CRM.Infrastructure.Shared
{
    public class EmailTemplateFactory : IEmailTemplateFactory
    {
        private readonly string _templateDirectory = "EmailTemplates";

        public async Task<string> GetTemplateAsync(EmailTemplateType templateType)
        {
            var fileName = $"{templateType}.html";
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "..", "AI.CRM.Infrastructure", "EmailTemplates", fileName);

            if (!File.Exists(filePath))
            {
                throw new InfrastructureException($"Template '{fileName}' not found in '{_templateDirectory}'.");
            }

            return await File.ReadAllTextAsync(filePath);
        }

    }

}
