using System.Text.Json.Serialization;

namespace CourierApi.Services.Generics.Dtos;

public class AutoShippingRequest
{
	[JsonPropertyName("AwbNumber")]
	public string AwbNumber { get; set; } = string.Empty;
}
