namespace CubicId.Sdk.API.Models;

internal class OtpResponse
{
	[JsonProperty("status")]
	public bool status; //Field offset: 0x10
	[JsonProperty("interval")]
	public int interval; //Field offset: 0x14
	[JsonProperty("otp")]
	public OtpTime otpTime; //Field offset: 0x18

	public OtpResponse() { }

}
