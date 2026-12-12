namespace PGCompany.DataSystem.DataObjects;

public sealed class 丁三丂下丅丝丛丏丟
{
	[JsonProperty("id")]
	public int ItemID; //Field offset: 0x10
	[JsonProperty("n")]
	public string ItemName; //Field offset: 0x18
	[JsonProperty("cl")]
	public bool IsClan; //Field offset: 0x20
	[JsonProperty("tr")]
	public bool IsTournament; //Field offset: 0x21
	[JsonProperty("dl")]
	public bool IsDLC; //Field offset: 0x22

	public 丁三丂下丅丝丛丏丟() { }

}
