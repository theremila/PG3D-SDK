//Type is in global namespace

internal class ModuleChestData
{
	private string _id; //Field offset: 0x10
	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty("id")]
	[SerializeField]
	internal 丛专上东业丐与丐丙 Type; //Field offset: 0x18
	[JsonProperty("time")]
	[SerializeField]
	internal 丁丕三丟业丟七专不 openTime; //Field offset: 0x1C
	[JsonProperty("open_price")]
	[SerializeField]
	internal 七丈丂专丐丒丄专东 openPrice; //Field offset: 0x28
	[JsonProperty("mods_count")]
	[SerializeField]
	internal 丁丕三丟业丟七专不 modulesCount; //Field offset: 0x30
	[JsonProperty("types_count")]
	[SerializeField]
	internal 丁丕三丟业丟七专不 modulesTypesCount; //Field offset: 0x38
	[JsonProperty("currency")]
	[SerializeField]
	internal 丁丕三丟业丟七专不 currencyReward; //Field offset: 0x40
	[SerializeField]
	internal 丘丗与东丂上且丑万 modulesList; //Field offset: 0x48

	internal 业丑丈东丛丁丅不丘 dropType
	{
		internal get { } //Length: 10
	}

	internal string id
	{
		internal get { } //Length: 110
	}

	public ModuleChestData() { }

	internal 业丑丈东丛丁丅不丘 get_dropType() { }

	internal string get_id() { }

	internal List<OfferItem> 丕东三专丕与丏丄业() { }

}
