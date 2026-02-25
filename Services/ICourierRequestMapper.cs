using CourierApi.Domain.Entities;
using CourierApi.Services.Generics.Dtos;

namespace CourierApi.Services;

public interface ICourierRequestMapper
{
	object MapRateRequest(CourierCode courier, RateRequest request);
	object MapShipmentRequest(CourierCode courier, CreateShipmentRequest request);
	object MapPickupRequest(CourierCode courier, PickupRequest request);
}
