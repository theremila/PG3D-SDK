//Type is in global namespace

internal class ModuleChestData
{
	private string _id; //Field offset: 0x10
	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty("id")]
	[SerializeField]
	internal 三丝丕专丛丂丘七丙 Type; //Field offset: 0x18
	[JsonProperty("time")]
	[SerializeField]
	internal 丑丑丗丂丝丗丕三专 openTime; //Field offset: 0x1C
	[JsonProperty("open_price")]
	[SerializeField]
	internal 丘丒七万丁丅下且丆 openPrice; //Field offset: 0x28
	[JsonProperty("mods_count")]
	[SerializeField]
	internal 丑丑丗丂丝丗丕三专 modulesCount; //Field offset: 0x30
	[JsonProperty("types_count")]
	[SerializeField]
	internal 丑丑丗丂丝丗丕三专 modulesTypesCount; //Field offset: 0x38
	[JsonProperty("currency")]
	[SerializeField]
	internal 丑丑丗丂丝丗丕三专 currencyReward; //Field offset: 0x40
	[SerializeField]
	internal 丛三上三三丆丂丌世 modulesList; //Field offset: 0x48

	internal 丞丘丄且丟一丘三不 dropType
	{
		internal get { } //Length: 10
	}

	internal string id
	{
		internal get { } //Length: 110
	}

	public ModuleChestData() { }

	internal 丞丘丄且丟一丘三不 get_dropType() { }

	internal string get_id() { }

	internal List<OfferItem> 丁一与东三丁不丐丐() { }

}
