using Microsoft.EntityFrameworkCore;
using TODOs.API.DB;
using TODOs.Models.Enums;

public static class ConfigDB
{
    public static void AddDb(this IServiceCollection services, IConfiguration config)
    {
        var connectionString = config.GetConnectionString("DefaultConnection");

        services.AddDbContextPool<Db>(o =>
        {
            o.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            o.UseNpgsql(connectionString, npgsql =>
            {
                npgsql.EnableRetryOnFailure();
                npgsql.CommandTimeout(30);
                npgsql.MapEnum<Role>("role");
                npgsql.MapEnum<Status>("status");
            });
        });
    }
}