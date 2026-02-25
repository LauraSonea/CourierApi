using AutoMapper;
using CourierApi.Services;
using CourierApi.Services.Dhl;
using CourierApi.Services.Generics;
using Microsoft.Extensions.Options;

namespace CourierApi.Helpers;

public static class AddServices
{
	public static IServiceCollection AddMappings(this IServiceCollection services)
	{
		services.AddSingleton(sp =>
		{
			var loggerFactory = sp.GetRequiredService<ILoggerFactory>();

			var config = new MapperConfiguration(cfg =>
			{
				cfg.AddProfile<MappingProfile>();
			}, loggerFactory);

			return config.CreateMapper();
		});

		services.AddScoped<ICourierRequestMapper, CourierRequestMapper>();
		return services;
	}

	public static IServiceCollection AddCouriers(this IServiceCollection services, IConfiguration configuration)
	{
		services.Configure<CourierConfiguration>(configuration.GetSection("Couriers:Dhl"));
		services.AddSingleton(sp =>
			sp.GetRequiredService<IOptions<CourierConfiguration>>().Value);

		services.AddScoped<ICourierFactory, CourierFactory>();

		services.AddScoped<DhlCourierManager>();
		services.AddScoped<ICourierManager, DhlCourierManager>();

		services.AddScoped<IShippingService, ShippingService>();

		return services;
	}
}
