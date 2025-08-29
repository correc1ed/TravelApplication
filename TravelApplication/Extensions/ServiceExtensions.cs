namespace TravelApplication.Extensions;

public static class ServiceExtensions
{
    public static void AddDatabaseContext(this IServiceCollection services, IConfiguration configuration)
    {
        //services.AddDbContext<DataContext>(options =>
        //    options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));
    }
    public static IServiceCollection AddServicesAndRepositories(this IServiceCollection services)
    {
        //services.AddScoped<IUserService, UserService>();

        return services;
    }
}
