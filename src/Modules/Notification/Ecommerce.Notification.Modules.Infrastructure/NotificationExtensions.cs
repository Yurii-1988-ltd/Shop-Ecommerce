using Ecommerce.Notification.Modules.Infrastructure.Adapters;
using Ecommerce.Notification.Modules.Infrastructure.Configuration;
using Ecommerce.Notification.Modules.Infrastructure.Services;
using Ecommerce.Notification.Modules.Infrastructure.Templates;
using System.Net.Http.Headers;

namespace Ecommerce.Notification.Modules.Infrastructure;

public static class NotificationsModuleExtensions
{
    public static IServiceCollection AddNotificationsModule(
        this IServiceCollection services,
        IConfiguration config)
    {
        // 1. MediatR
        services.AddMediatR(cfg =>
            cfg.RegisterServicesFromAssembly(
                typeof(INotificationService).Assembly));

        // 2. PostgreSQL
        var connectionString =
            config.GetConnectionString("notifications")
            ?? throw new InvalidOperationException(
                "Connection string 'notifications' is not configured.");

        services.AddNpgsqlDataSource(
            connectionString,
            serviceKey: "notification");

        services.AddDbContext<NotificationsContext>((sp, options) =>
        {
            var dataSource =
                sp.GetRequiredKeyedService<NpgsqlDataSource>(
                    "notification");

            options.UseNpgsql(dataSource);
        });

        // 3. MassTransit
        services.AddCustomTransit(
            config,
            typeof(NotificationsModuleExtensions).Assembly);

        // 4. SMTP configuration
        var smtpOptions = config
            .GetSection("SmtpOptions")
            .Get<SmtpOptions>()
            ?? throw new InvalidOperationException(
                "SmtpOptions configuration is not configured.");

        // 5. FluentEmail + SMTP
        // Liquid rendering is handled by our custom
        // IEmailTemplateRenderer implementation.
        services
            .AddFluentEmail(
                smtpOptions.FromEmail,
                smtpOptions.FromName)
            .AddSmtpSender(
                smtpOptions.Host,
                smtpOptions.Port);

        // 6. Application services
        services.AddScoped<
            INotificationUnitOfWork,
            NotificationsUnitOfWork>();

        services.AddScoped<
            INotificationRepository,
            NotificationRepository>();

        services.AddScoped<
            IEmailSender,
            FluentEmailSender>();

        services.AddScoped<
            IEmailTemplateRenderer,
            LiquidEmailTemplateRenderer>();

        services.AddScoped<
            INotificationService,
            NotificationService>();

        // 7. Admin real-time alert client
        var adminBaseUrl = config["AdminNotifications:BaseUrl"]
            ?? throw new InvalidOperationException(
                "AdminNotifications:BaseUrl is not configured.");
        services.AddHttpClient<IAdminOrderAlertSender, AdminOrderAlertHttpClient>(client =>
        {
            client.BaseAddress = new Uri(adminBaseUrl, UriKind.Absolute);
            client.Timeout = TimeSpan.FromSeconds(10);
        });

        var internalApiKey = config["AdminNotifications:InternalApiKey"];

        services
            .AddHttpClient<
                IAdminOrderAlertSender,
                AdminOrderAlertHttpClient>(client =>
                {
                    client.BaseAddress = new Uri(
                        adminBaseUrl,
                        UriKind.Absolute);
                    client.Timeout = TimeSpan.FromSeconds(10);
                    client.DefaultRequestHeaders.Accept.Add(
                        new MediaTypeWithQualityHeaderValue("application/json"));

                    if (!string.IsNullOrWhiteSpace(internalApiKey))
                    {
                        client.DefaultRequestHeaders.Add(
                            "X-Internal-Api-Key",
                            internalApiKey);
                    }
                });


        return services;
    }

    public static async Task ApplyNotificationsMigrationsAsync(
        this IHost host)
    {
        using var scope = host.Services.CreateScope();

        var context = scope.ServiceProvider
            .GetRequiredService<NotificationsContext>();

        await context.Database.MigrateAsync();
    }
}