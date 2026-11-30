//Type is in global namespace

internal class PlaceableItemProperties
{
	public class Upgrade
	{
		[JsonConverter(typeof(丅世丂丁万丁万丟丘))]
		[JsonProperty("rp")]
		[SerializeField]
		internal 丁丕三丟业丟七专不 rewardPoints; //Field offset: 0x10
		[JsonConverter(typeof(丅世丂丁万丁万丟丘))]
		[JsonProperty("u")]
		[SerializeField]
		internal 丁丕三丟业丟七专不 upgradeCards; //Field offset: 0x18
		[JsonConverter(typeof(丅世丂丁万丁万丟丘))]
		[JsonProperty("t")]
		[SerializeField]
		internal 丁丕三丟业丟七专不 upgradeTime; //Field offset: 0x20
		[JsonConverter(typeof(丅世丂丁万丁万丟丘))]
		[JsonProperty("p")]
		[SerializeField]
		internal 丁丕三丟业丟七专不 Power; //Field offset: 0x28

		public Upgrade() { }

	}

	[JsonProperty("id")]
	[SerializeField]
	internal string ItemId; //Field offset: 0x10
	[JsonProperty("w")]
	[SerializeField]
	internal float sortingWeight; //Field offset: 0x18
	[JsonProperty("cd")]
	[SerializeField]
	internal 丛专丛丐丒丝丛三一 clanDivision; //Field offset: 0x1C
	[JsonProperty("ir")]
	[SerializeField]
	internal ItemRarity ItemRarity; //Field offset: 0x20
	[JsonConverter(typeof(与丁丄丕丘上丁业丏))]
	[JsonProperty("p")]
	[SerializeField]
	internal 丂七丙丟丛东丄丑丑 price; //Field offset: 0x28
	[JsonConverter(typeof(丅世丂丁万丁万丟丘))]
	[JsonProperty("e")]
	[SerializeField]
	internal 丁丕三丟业丟七专不 energy; //Field offset: 0x68
	[JsonProperty("u")]
	[SerializeField]
	internal List<Upgrade> Upgrades; //Field offset: 0x70

	public PlaceableItemProperties() { }

}
