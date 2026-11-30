namespace PGCompany.DataObjects;

[JsonObject(MemberSerialization::OptIn (1))]
public class 丂世丗世业与丐丑丆
{
	[JsonProperty("On")]
	public Nullable<Boolean> enabled; //Field offset: 0x10
	[JsonProperty("WD")]
	public Nullable<Boolean> weaponDex; //Field offset: 0x12
	[JsonProperty("T")]
	public Nullable<Boolean> ticketsAvailable; //Field offset: 0x14
	[JsonProperty("L")]
	public int level; //Field offset: 0x18
	[JsonProperty("L3")]
	public int level3; //Field offset: 0x1C
	[JsonProperty("G")]
	public int grade; //Field offset: 0x20
	[JsonProperty("PC")]
	public float priceCoeff; //Field offset: 0x24
	[JsonProperty("BC")]
	public Nullable<Int32> buyCurrency; //Field offset: 0x28
	[JsonProperty("UC")]
	public Nullable<Int32> upgradeCurrency; //Field offset: 0x30
	[JsonProperty("AA")]
	public bool almanachAdsAvailable; //Field offset: 0x38
	[JsonProperty("AvA")]
	public Nullable<Int32> availableForBuy; //Field offset: 0x3C
	[JsonProperty("HC")]
	public Nullable<Int32> hiddenFromCraft; //Field offset: 0x44

	public 丂世丗世业与丐丑丆() { }

}
