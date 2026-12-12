namespace PGCompany.DataObjects;

[JsonObject(MemberSerialization::OptIn (1))]
internal class 丌不丛东一丟不丆丝
{
	private string 丙万丙业丞丈丘丐丐; //Field offset: 0x10
	[JsonProperty("i", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal int ItemIndexTable; //Field offset: 0x18
	[JsonProperty("d", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal string ItemIdTable; //Field offset: 0x20
	[JsonProperty("r", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool HasReceipt; //Field offset: 0x28
	[JsonProperty("t")]
	internal GiftCategoryType ItemType; //Field offset: 0x2C
	[JsonProperty("s")]
	internal GiftSettingType Setting; //Field offset: 0x30
	[JsonProperty("e", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool ItemEnabled; //Field offset: 0x34

	internal string 丏丆七不丆丁七上不
	{
		internal get { } //Length: 95
	}

	public 丌不丛东一丟不丆丝() { }

	internal string 丐丆丘七丐丌与丝丌() { }

}
