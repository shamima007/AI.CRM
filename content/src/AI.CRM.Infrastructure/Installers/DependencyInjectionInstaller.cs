using AI.CRM.Application.Shared;
using AI.CRM.Domain;
using AI.CRM.Domain.Customers;
using AI.CRM.Domain.Customers.DomainEvents;
using AI.CRM.Domain.Orders;
using AI.CRM.Infrastructure.Authentication;
using AI.CRM.Infrastructure.BackgroundTasks;
using AI.CRM.Infrastructure.Events;
using AI.CRM.Infrastructure.Exceptions;
using AI.CRM.Infrastructure.Persistance.Configuration.Domain.Customers;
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
            builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
            builder.Services.AddScoped<IOrderRepository, OrderRepository>();
            builder.Services.AddTransient<IDateTimeProvider, DateTimeProvider>();
            builder.Services.AddTransient<IDomainEventDispatcher, DomainEventDispatcher>();
            builder.Services.AddHostedService<DomainEventsProcessor>();
            builder.Services.AddHostedService<IntegrationEventsProcessor>();

            builder.Services.AddTransient<CustomerCreatedEventMapper>();
            builder.Services.AddSingleton<EventMapperFactory>(provider =>
            {
                var mappers = new Dictionary<Type, IEventMapper>
                {
                    { typeof(CustomerCreatedDomainEvent), provider.GetRequiredService<CustomerCreatedEventMapper>() },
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
            builder.Services.AddScoped<ICustomerReadService, CustomerReadService>();
            builder.Services.AddScoped<IAdminReadService, AdminReadService>();
            builder.Services.AddHttpClient<IAuthenticationService, KeycloakAuthenticationService>();

        }

    }
}
