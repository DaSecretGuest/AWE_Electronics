using Microsoft.Extensions.DependencyInjection;
using AWE.BLL.Interfaces;
using AWE.BLL.Services;

namespace AWE.BLL
{
    public static class AweBusinessConfig
    {
        public static IServiceCollection AddAweBusiness(this IServiceCollection services)
        {
            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IInventoryService, InventoryService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<IReportService, ReportService>();
            services.AddScoped<IShipmentService, ShipmentService>();

            return services;
        }
    }
}
