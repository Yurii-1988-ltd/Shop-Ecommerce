
using Ecommerce.Notification.Modules.Infrastructure.Adapters;
using Ecommerce.Notification.Modules.Infrastructure.Configuration;
using Ecommerce.Notification.Modules.Infrastructure.Services;
using Ecommerce.Notification.Modules.Infrastructure.Templates;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Mail;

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
        

        // 4. SMTP configuration
        var smtpOptions = config
            .GetSection("SmtpOptions")
            .Get<SmtpOptions>()
            ?? throw new InvalidOperationException(
                "SmtpOptions configuration is not configured.");

        // 5. FluentEmail + SMTP
        services
     .AddFluentEmail(
         smtpOptions.FromEmail,
         smtpOptions.FromName)
     .AddSmtpSender(() =>
     {
         var smtpClient = new SmtpClient(
             smtpOptions.Host,
             smtpOptions.Port)
         {
             EnableSsl = smtpOptions.UseSsl,
             UseDefaultCredentials = false,
             DeliveryMethod = SmtpDeliveryMethod.Network
         };

         if (!string.IsNullOrWhiteSpace(smtpOptions.Username))
         {
             smtpClient.Credentials = new NetworkCredential(
                 smtpOptions.Username,
                 smtpOptions.Password);
         }

         return smtpClient;
     });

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

        // 7. Admin notification client
      

        var adminBaseUrl = config["AdminNotifications:BaseUrl"];

        if (!Uri.TryCreate(
                adminBaseUrl,
                UriKind.Absolute,
                out var adminUri) ||
            (adminUri.Scheme != Uri.UriSchemeHttp &&
             adminUri.Scheme != Uri.UriSchemeHttps))
        {
            throw new InvalidOperationException(
                "AdminNotifications:BaseUrl must be a valid absolute HTTP/HTTPS URL.");
        }

        var internalApiKey = config[
            "AdminNotifications:InternalApiKey"];

        if (string.IsNullOrWhiteSpace(internalApiKey))
        {
            throw new InvalidOperationException(
                "AdminNotifications:InternalApiKey is not configured.");
        }

        services.AddHttpClient<
            IAdminOrderAlertSender,
            AdminOrderAlertHttpClient>(client =>
            {
                client.BaseAddress = adminUri;
                client.Timeout = TimeSpan.FromSeconds(10);

                client.DefaultRequestHeaders.Accept.Add(
                    new MediaTypeWithQualityHeaderValue(
                        "application/json"));

                client.DefaultRequestHeaders.Add(
                    "X-Internal-Api-Key",
                    internalApiKey);
            });

        return services;
    }

    public static async Task ApplyNotificationsMigrationsAsync(
        this IHost host)
    {
        await using var scope = host.Services.CreateAsyncScope();

        var context = scope.ServiceProvider
            .GetRequiredService<NotificationsContext>();

        await context.Database.MigrateAsync();
    }
}
