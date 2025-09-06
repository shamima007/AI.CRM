using AI.CRM.Application.Shared;
using AI.CRM.Domain;
using AI.CRM.Domain.Members;
using AI.CRM.Domain.Members.DomainEvents;
using AI.CRM.Domain.Orders;
using AI.CRM.Infrastructure.Authentication;
using AI.CRM.Infrastructure.BackgroundTasks;
using AI.CRM.Infrastructure.Events;
using AI.CRM.Infrastructure.Exceptions;
using AI.CRM.Infrastructure.Persistance.Configuration.Domain.Members;
using AI.CRM.Infrastructure.Persistance.Configuration.Domain.Orders;
using AI.CRM.Infrastructure.ReadServices;
using AI.CRM.Infrastructure.Shared;
using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace AI.CRM.Infrastructure.Installers
{
    public static class DependencyInjectionInstaller
    {
        public static void InstallDependencyInjectionRegistrations(this WebApplicationBuilder builder)
        {
            builder.Services.AddHttpContextAccessor();
            builder.Services.AddScoped<IMemberRepository, MemberRepository>();
            builder.Services.AddScoped<IOrderRepository, OrderRepository>();
            builder.Services.AddTransient<IDateTimeProvider, DateTimeProvider>();
            builder.Services.AddTransient<IDomainEventDispatcher, DomainEventDispatcher>();
            builder.Services.AddHostedService<DomainEventsProcessor>();
            builder.Services.AddHostedService<IntegrationEventsProcessor>();

            builder.Services.AddTransient<MemberCreatedEventMapper>();
            builder.Services.AddSingleton<EventMapperFactory>(provider =>
            {
                var mappers = new Dictionary<Type, IEventMapper>
                {
                    { typeof(MemberCreatedDomainEvent), provider.GetRequiredService<MemberCreatedEventMapper>() },
                };

                return new EventMapperFactory(mappers);
            });
            builder.Services.AddValidatorsFromAssemblyContaining<IApplicationValidator>(ServiceLifetime.Transient);
            builder.Services.AddProblemDetails();
            builder.Services.AddExceptionHandler<CommandValidationExceptionHandler>();
            builder.Services.AddSingleton<ICacheService, CacheService>();
            builder.Services.AddScoped<IEmailService, EmailService>();
            builder.Services.AddScoped<IEmailTemplateFactory, EmailTemplateFactory>();
            builder.Services.AddScoped<OrderDomainService>();
            builder.Services.AddScoped<IOrderReadService, OrderReadService>();
            builder.Services.AddScoped<IMemberReadService, MemberReadService>();
            builder.Services.AddScoped<IAdminReadService, AdminReadService>();
            builder.Services.AddHttpClient<IAuthenticationService, KeycloakAuthenticationService>();

        }

    }
}
