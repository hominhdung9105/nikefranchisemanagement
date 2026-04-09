using Mail.Application.Common.Interfaces.Services;
using Mail.Application.IntegrationEventHandlers;
using Mail.Infrastructure.Services;
using Mail.Infrastructure.Settings;
using Scalar.AspNetCore;
using Shared.Common.Extensions;
using Shared.EventBus.Abstractions;
using Shared.EventBus.Extensions;
using Shared.IntegrationEvents.Events.Mail;

namespace Mail.API.Extensions;

public static class HostingExtensions
{
    public static WebApplicationBuilder AddMailHosting(this WebApplicationBuilder builder)
    {
        builder.Services.AddCors(options =>
            options.AddPolicy("AllowAll", policy =>
                policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

        builder.Services.AddControllers();
        builder.Services.AddOpenApi();
        builder.Services.AddHealthChecks();

        builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));
        builder.Services.AddScoped<ISmtpEmailSender, SmtpEmailSender>();
        builder.Services.AddScoped<IEmailTemplateRenderer, EmailTemplateRenderer>();

        builder.Services.AddScoped<ApplicationSubmittedEmailRequestedIntegrationEventHandler>();
        builder.Services.AddScoped<ApplicationApprovedEmailRequestedIntegrationEventHandler>();
        builder.Services.AddScoped<ApplicationRejectedEmailRequestedIntegrationEventHandler>();
        builder.Services.AddScoped<ConsultantAssignedEmailRequestedIntegrationEventHandler>();
        builder.Services.AddScoped<SiteInspectionApprovedEmailRequestedIntegrationEventHandler>();
        builder.Services.AddScoped<SiteInspectionRejectedEmailRequestedIntegrationEventHandler>();
        builder.Services.AddScoped<ContractNotificationEmailRequestedIntegrationEventHandler>();
        builder.Services.AddScoped<ContractSentEmailRequestedIntegrationEventHandler>();
        builder.Services.AddScoped<FranchiseeWelcomeEmailRequestedIntegrationEventHandler>();
        builder.Services.AddScoped<StaffWelcomeEmailRequestedIntegrationEventHandler>();
        builder.Services.AddScoped<EmailVerificationOtpRequestedIntegrationEventHandler>();
        builder.Services.AddScoped<PasswordResetOtpRequestedIntegrationEventHandler>();
        builder.Services.AddScoped<ContractSigningOtpRequestedIntegrationEventHandler>();

        var rabbitMqHost = builder.Configuration.GetValue<string>("RabbitMQ:Host") ?? "rabbitmq";
        builder.Services.AddEventBus(rabbitMqHost);

        return builder;
    }

    public static WebApplication ConfigureMailPipeline(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference();
        }

        if (!app.Environment.IsDevelopment())
            app.UseHttpsRedirection();

        app.UseCors("AllowAll");
        app.UseGlobalResponseMiddleware();
        app.MapControllers();
        app.MapHealthChecks("/health");
        app.UseMailEventSubscriptions();
        return app;
    }

    public static WebApplication UseMailEventSubscriptions(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("MailEventSubscriptions");

        try
        {
            var eventBus = scope.ServiceProvider.GetRequiredService<IEventBus>();
            eventBus.Subscribe<ApplicationSubmittedEmailRequestedIntegrationEvent, ApplicationSubmittedEmailRequestedIntegrationEventHandler>();
            eventBus.Subscribe<ApplicationApprovedEmailRequestedIntegrationEvent, ApplicationApprovedEmailRequestedIntegrationEventHandler>();
            eventBus.Subscribe<ApplicationRejectedEmailRequestedIntegrationEvent, ApplicationRejectedEmailRequestedIntegrationEventHandler>();
            eventBus.Subscribe<ConsultantAssignedEmailRequestedIntegrationEvent, ConsultantAssignedEmailRequestedIntegrationEventHandler>();
            eventBus.Subscribe<SiteInspectionApprovedEmailRequestedIntegrationEvent, SiteInspectionApprovedEmailRequestedIntegrationEventHandler>();
            eventBus.Subscribe<SiteInspectionRejectedEmailRequestedIntegrationEvent, SiteInspectionRejectedEmailRequestedIntegrationEventHandler>();
            eventBus.Subscribe<ContractNotificationEmailRequestedIntegrationEvent, ContractNotificationEmailRequestedIntegrationEventHandler>();
            eventBus.Subscribe<ContractSentEmailRequestedIntegrationEvent, ContractSentEmailRequestedIntegrationEventHandler>();
            eventBus.Subscribe<FranchiseeWelcomeEmailRequestedIntegrationEvent, FranchiseeWelcomeEmailRequestedIntegrationEventHandler>();
            eventBus.Subscribe<StaffWelcomeEmailRequestedIntegrationEvent, StaffWelcomeEmailRequestedIntegrationEventHandler>();
            eventBus.Subscribe<EmailVerificationOtpRequestedIntegrationEvent, EmailVerificationOtpRequestedIntegrationEventHandler>();
            eventBus.Subscribe<PasswordResetOtpRequestedIntegrationEvent, PasswordResetOtpRequestedIntegrationEventHandler>();
            eventBus.Subscribe<ContractSigningOtpRequestedIntegrationEvent, ContractSigningOtpRequestedIntegrationEventHandler>();
            logger.LogInformation("Mail integration event subscriptions configured.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to configure mail integration event subscriptions at startup.");
            throw;
        }

        return app;
    }
}


