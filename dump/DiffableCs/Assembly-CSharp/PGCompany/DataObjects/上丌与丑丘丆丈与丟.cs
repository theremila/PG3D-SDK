namespace PGCompany.DataObjects;

[JsonObject(MemberSerialization::OptIn (1))]
internal class 上丌与丑丘丆丈与丟
{
	private string 丛丂丈丐丟丅世专丒; //Field offset: 0x10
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

	internal string 万丟不丕丅丛丗专丅
	{
		internal get { } //Length: 95
	}

	public 上丌与丑丘丆丈与丟() { }

	internal string 专上与东丑丄丟丘丆() { }

}
