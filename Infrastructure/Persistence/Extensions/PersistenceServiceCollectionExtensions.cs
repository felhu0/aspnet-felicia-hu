using Infrastructure.Persistence.Contexts;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Infrastructure.Persistence.Extensions;

public static class PersistenceServiceCollectionExtensions
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        var useInMemory = configuration.GetValue<bool>("UseSqliteInMemory");

        if (environment.IsDevelopment() && useInMemory)
        {
            services.AddSingleton<SqliteConnection>(_ =>
            {
                var connection = new SqliteConnection(
                    configuration.GetConnectionString("SqliteConnection"));

                connection.Open();
                return connection;
            });

            services.AddDbContext<PersistenceContext>((sp, options) =>
            {
                var connection = sp.GetRequiredService<SqliteConnection>();
                options.UseSqlite(connection);
            });
        }
        else
        {
            services.AddDbContext<PersistenceContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("SqlConnection")));
        }

        return services;
    }
}
