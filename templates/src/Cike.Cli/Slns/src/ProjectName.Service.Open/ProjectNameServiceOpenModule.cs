namespace ProjectName.Service.Open;

[DependsOn([
    typeof(ProjectNameApplicationModule),
    typeof(ProjectNameEntityFrameworkCoreModule),
    typeof(CikeAspNetCoreMinimalApiModule),
    ])]
public class ProjectNameServiceOpenModule : CikeModule
{
    public override async Task ConfigureServicesAsync(ServiceConfigurationContext context)
    {

        context.Services.AddCikeSwagger("ProjectName", options =>
        {
            options.MapType<long>(() => new OpenApiSchema { Type = "string", Format = "int64" });
        });
        await base.ConfigureServicesAsync(context);
    }

    public override async Task InitializeAsync(ApplicationInitializationContext context)
    {
        var app = context.GetApplicationBuilder();
        var routeBuilder = context.GetEndpointRouteBuilder();
#if DEBUG
        app.UseCikeSwaggerUI("ProjectName");
#endif
        await base.InitializeAsync(context);
    }
}
