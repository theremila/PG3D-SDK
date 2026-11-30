namespace CubicId.Sdk.API.Models;

internal class OtpTime
{
	[JsonProperty("expires_in")]
	public int expiresIn; //Field offset: 0x10

	public OtpTime() { }

}
