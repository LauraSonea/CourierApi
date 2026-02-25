using CourierApi.Domain.Entities;

namespace CourierApi.Services;

public interface ICourierFactory
{
	ICourierManager GetCourier(CourierCode courierCode);
}
