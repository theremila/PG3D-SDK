namespace Rilisoft.Offers;

internal class 七丛丄丂丞三丐万专
{
	public class OfferCommonItemSetting
	{
		[JsonProperty("unique")]
		internal List<String> Unique; //Field offset: 0x10
		[JsonProperty("count")]
		internal int Count; //Field offset: 0x18

		public OfferCommonItemSetting() { }

		public virtual string ToString() { }

	}

	public class OfferSetting
	{
		[JsonProperty("price")]
		internal int Price; //Field offset: 0x10
		[JsonProperty("armor")]
		internal int Armor; //Field offset: 0x14
		[JsonProperty("cape")]
		internal int Cape; //Field offset: 0x18
		[JsonProperty("mask")]
		internal int Mask; //Field offset: 0x1C
		[JsonProperty("hat")]
		internal int Hat; //Field offset: 0x20
		[JsonProperty("boots")]
		internal int Boots; //Field offset: 0x24
		[JsonProperty("glider")]
		internal int Glider; //Field offset: 0x28
		[JsonProperty("transport")]
		internal int Transport; //Field offset: 0x2C
		[JsonProperty("vip")]
		internal int Vip; //Field offset: 0x30
		[JsonProperty("gacha")]
		internal int Gacha; //Field offset: 0x34
		[JsonProperty("event")]
		internal int Event; //Field offset: 0x38
		[JsonProperty("weapons")]
		internal List<OfferWeaponSetting> Weapons; //Field offset: 0x40
		[JsonProperty("lobbyItems")]
		internal List<OfferCommonItemSetting> LobbyItems; //Field offset: 0x48
		[JsonProperty("pets")]
		internal List<OfferCommonItemSetting> Pets; //Field offset: 0x50
		[JsonProperty("gadgets")]
		internal List<OfferCommonItemSetting> Gadgets; //Field offset: 0x58
		[JsonProperty("items")]
		internal List<String> OfferItemIds; //Field offset: 0x60
		private List<OfferItem> _offerItems; //Field offset: 0x68

		internal List<OfferItem> OfferItems
		{
			internal get { } //Length: 262
		}

		public OfferSetting() { }

		internal List<OfferItem> get_OfferItems() { }

		public virtual string ToString() { }

		[CompilerGenerated]
		private void 与丈不丁丂业世丁丗(string 丈丞丗丞丞丂世丆丒) { }

	}

	public class OfferWeaponSetting
	{
		[JsonProperty("rarity")]
		internal string Rarity; //Field offset: 0x10
		[JsonProperty("unique")]
		internal string Unique; //Field offset: 0x18
		[JsonProperty("count")]
		internal int Count; //Field offset: 0x20

		public OfferWeaponSetting() { }

		public virtual string ToString() { }

	}

	[JsonProperty("i_payment_period")]
	internal int PaymentPeriod; //Field offset: 0x10
	[JsonProperty("i_season")]
	internal int SeasonId; //Field offset: 0x14
	[JsonProperty("i_count")]
	internal int Count; //Field offset: 0x18
	[JsonProperty("i_life_time")]
	internal int LifeTime; //Field offset: 0x1C
	[JsonProperty("i_life_time_cap")]
	internal int LifeTimeForCapPlayers; //Field offset: 0x20
	[JsonProperty("tc")]
	internal Dictionary<Int32, List`1<Int32>> TierConfig; //Field offset: 0x28
	[JsonProperty("pc")]
	internal Dictionary<String, Dictionary`2<Int32, Int32>> PaymentConfig; //Field offset: 0x30
	[JsonProperty("offers")]
	internal Dictionary<Int32, List`1<OfferSetting>> OffersConfig; //Field offset: 0x38
	[JsonProperty("sales_amount")]
	internal Dictionary<Int32, Int32> SalesAmount; //Field offset: 0x40

	public 七丛丄丂丞三丐万专() { }

}
