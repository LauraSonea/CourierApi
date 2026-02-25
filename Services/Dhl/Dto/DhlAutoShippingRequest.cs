using CourierApi.Domain.Entities;
using CourierApi.Services.Generics.Dtos;
using System.Text.Json.Serialization;

namespace CourierApi.Services.Dhl.Dto;

public class DhlAutoShippingRequest : AutoShippingRequest
{
	[JsonPropertyName("courierCode")]
	public CourierCode CourierCode { get; } = CourierCode.DHL;
}
