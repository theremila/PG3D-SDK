//Type is in global namespace

internal class PlaceableItemProperties
{
	public class Upgrade
	{
		[JsonConverter(typeof(世七丟丘丙丞丒丞丝))]
		[JsonProperty("rp")]
		[SerializeField]
		internal 丑丑丗丂丝丗丕三专 rewardPoints; //Field offset: 0x10
		[JsonConverter(typeof(世七丟丘丙丞丒丞丝))]
		[JsonProperty("u")]
		[SerializeField]
		internal 丑丑丗丂丝丗丕三专 upgradeCards; //Field offset: 0x18
		[JsonConverter(typeof(世七丟丘丙丞丒丞丝))]
		[JsonProperty("t")]
		[SerializeField]
		internal 丑丑丗丂丝丗丕三专 upgradeTime; //Field offset: 0x20
		[JsonConverter(typeof(世七丟丘丙丞丒丞丝))]
		[JsonProperty("p")]
		[SerializeField]
		internal 丑丑丗丂丝丗丕三专 Power; //Field offset: 0x28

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
	internal 与丟专丟丑丘丂上丆 clanDivision; //Field offset: 0x1C
	[JsonProperty("ir")]
	[SerializeField]
	internal ItemRarity ItemRarity; //Field offset: 0x20
	[JsonConverter(typeof(丑丗与且丞丄丌业丞))]
	[JsonProperty("p")]
	[SerializeField]
	internal 上丕丂业丈丐七丆上 price; //Field offset: 0x28
	[JsonConverter(typeof(世七丟丘丙丞丒丞丝))]
	[JsonProperty("e")]
	[SerializeField]
	internal 丑丑丗丂丝丗丕三专 energy; //Field offset: 0x68
	[JsonProperty("u")]
	[SerializeField]
	internal List<Upgrade> Upgrades; //Field offset: 0x70

	public PlaceableItemProperties() { }

}
