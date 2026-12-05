using Ecommerce.API.Swagger;
using Ecommerce.Infrastructure.Messaging;
using Ecommerce.Inventory.Modules.Infrastructure;
using Ecommerce.Localization.Modules.Infrastructure;
using Ecommerce.Localization.Modules.Presentation;
using Ecommerce.Notification.Modules.Infrastructure;
using Ecommerce.Notification.Modules.Presentation.Notifications;
using Ecommerce.Promotions.Modules.Presentation.Promotions;
using Ecommerce.Shippings.Modules.Presentation;
using Export.Infrastructure;
using QuestPDF.Infrastructure;

internal class Program
{
    private static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        QuestPDF.Settings.License = LicenseType.Community;
        builder.Environment.WebRootPath =
            Path.Combine(builder.Environment.ContentRootPath, "wwwroot");

        builder.AddServiceDefaults<GlobalExceptionHandler>();

        builder.Services.AddSwaggerDocumentation();
       builder.Services.AddAntiforgery();
        builder.Services.AddCors();

        builder.Services.AddExportModule();

        builder.Services.AddTransient(
            typeof(IPipelineBehavior<,>),
            typeof(ValidationBehavior<,>));

        builder.Services.AddCustomTransit(
            builder.Configuration,
            typeof(NotificationsModuleExtensions).Assembly);

        builder.Services
            .AddModule<UsersModule>(builder.Configuration)
            .AddModule<IdentityModule>(builder.Configuration)
            .AddModule<ProductsModule>(builder.Configuration)
            .AddModule<CartsModule>(builder.Configuration)
            .AddModule<OrdersModule>(builder.Configuration)
            .AddModule<InventoriesModule>(builder.Configuration)
            .AddModule<NotificationModule>(builder.Configuration)
            .AddModule<LocalizationModule>(builder.Configuration)
            .AddModule<PromotionsModule>(builder.Configuration)
            .AddModule<ShippingModule>(builder.Configuration);


    //   builder.Services.AddSingleton<IMongoContext, MongoContext>();

        builder.Services.ConfigureHttpJsonOptions(options =>
        {
            options.SerializerOptions.Converters.Add(
                new JsonStringEnumConverter(JsonNamingPolicy.CamelCase));

            options.SerializerOptions.PropertyNameCaseInsensitive = true;
        });


        var app = builder.Build();
        await app.ApplyNotificationsMigrationsAsync();

        await app.ApplyLocalizationMigrationsAsync();

        app.UseCors(policy => policy
            .AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader());

        await app.MigrateDatabaseAsync();

        app.UseExceptionHandler();
        app.UseHttpsRedirection();

        app.UseStaticFiles();

        ProductModuleExtensions.UseWebApplicationExtensions(app);

        app.UseSwaggerDocumentation();

        app.UseAuthentication();
        app.UseAuthorization();
        app.UseLocalization();

        app.MapDefaultEndpoints();
        app.MapModules();

        await app.RunAsync();
    }
}