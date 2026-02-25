using CourierApi.Domain.Entities;
using CourierApi.Services.Generics.Dtos;
using System.Text.Json.Serialization;

namespace CourierApi.Services.Dhl.Dto;

public class DhlRateRequest : RateRequest
{
	[JsonPropertyName("courierCode")]
	public CourierCode CourierCode { get; } = CourierCode.DHL;
}

public class DhlRateResponse : RateResponse
{
	[JsonPropertyName("courierCode")]
	public CourierCode CourierCode { get; } = CourierCode.DHL;
}