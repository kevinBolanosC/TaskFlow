using System.Data.Common;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using TaskFlow_API.Data;

namespace TaskFlowTest.Infrastructure
{
    public class TaskFlowTestFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(
            IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");

            builder.ConfigureTestServices(services =>
            {
                // Quitar la configuración original de SQL Server
                services.RemoveAll<
                    IDbContextOptionsConfiguration<TaskFlowDbContext>>();

                services.RemoveAll<
                    DbContextOptions<TaskFlowDbContext>>();

                services.RemoveAll<TaskFlowDbContext>();
                services.RemoveAll<DbConnection>();

                // Crear una conexión SQLite en memoria
                services.AddSingleton<DbConnection>(_ =>
                {
                    var connection = new SqliteConnection(
                        "Data Source=:memory:");

                    connection.Open();

                    return connection;
                });

                // Registrar DbContext utilizando SQLite
                services.AddDbContext<TaskFlowDbContext>(
                    (serviceProvider, options) =>
                    {
                        var connection = serviceProvider
                            .GetRequiredService<DbConnection>();

                        options.UseSqlite(connection);
                    });
            });
        }
    }
}