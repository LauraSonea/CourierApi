using CourierApi.Domain.Entities;
using CourierApi.Services.Dhl;

namespace CourierApi.Services;

public class CourierFactory(IServiceProvider provider)
	: ICourierFactory
{
	public ICourierManager GetCourier(CourierCode courierCode)
		=>
		courierCode switch
		{
			CourierCode.DHL => provider.GetRequiredService<DhlCourierManager>(),
			_ => throw new NotSupportedException($"Courier '{courierCode}' not supported.")
		};
}
