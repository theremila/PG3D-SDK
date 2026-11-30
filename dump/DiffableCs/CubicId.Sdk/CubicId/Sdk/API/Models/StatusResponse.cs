namespace CubicId.Sdk.API.Models;

internal class StatusResponse
{
	public class Account
	{
		[JsonProperty("id")]
		public int cubicId; //Field offset: 0x10
		[JsonProperty("email")]
		public string email; //Field offset: 0x18

		public Account() { }

	}

	[JsonProperty("status")]
	public bool status; //Field offset: 0x10
	[JsonProperty("account")]
	public Account account; //Field offset: 0x18

	public StatusResponse() { }

}
