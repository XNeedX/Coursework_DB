using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using MusicStore.Application.Interfaces;
using MusicStore.Application.Services;
using System.Reflection;

namespace MusicStore.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplicationLayer(this IServiceCollection services)
        {
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<ISaleService, SaleService>();
            services.AddScoped<ISupplyService, SupplyService>();
            services.AddScoped<IRepairService, RepairService>();
            services.AddScoped<IReportService, ReportService>();

            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

            return services;
        }
    }
}