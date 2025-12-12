using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using AWE.DAL.DbContextFolder;
using AWE.DAL.Repositories.Interfaces;
using AWE.DAL.Repositories.Implementations;


namespace AWE.DAL
{
    public static class DataAccessConfig
    {
        public static IServiceCollection AddDataAccess(
            this IServiceCollection services,
            string connectionString)
        {
            services.AddDbContext<AweDbContext>(options =>
                options.UseSqlServer(connectionString));

            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();

            return services;
        }
    }
}
