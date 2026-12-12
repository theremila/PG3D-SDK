namespace PGCompany.MainStore;

internal class 丕丐万丙丗丆上丁七 : 丐世且东丐一丛丂丐, 丆不上丘一七丏且七
{
	internal enum 丅三丐丅丈丁丗三与 : int
	{
		None = 0,
		Rarity = 1,
		FirstItemName = 2,
		SkinAndUpgrade = 3,
	}

	public 丅三丐丅丈丁丗三与 丙不丒且丞业万丒一; //Field offset: 0xD0
	public string 丈不业与东丟丟且一; //Field offset: 0xD8
	public ItemRarity 丒且与丛丝丈一丐丛; //Field offset: 0xE0
	public OfferItem 丘且丞丗丟丝丟东丏; //Field offset: 0xE8
	public string 丈丏且业丒丈与三与; //Field offset: 0xF0
	[CompilerGenerated]
	private OfferModule <丞丝丂与下丗丅业下>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private string <专丞丒丏不丆丘下丆>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private 丈丌不丟丟万丌上世 <丕丟丐丂丗与上上专>k__BackingField; //Field offset: 0x108

	[JsonProperty("offer-id", NullValueHandling = NullValueHandling::Ignore (1))]
	public private override string BindedOfferId
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	[JsonProperty("offer-module", NullValueHandling = NullValueHandling::Ignore (1))]
	public private override OfferModule OfferModule
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	[JsonIgnore]
	public private override 丈丌不丟丟万丌上世 与业下世上丌七业丟
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal 丕丐万丙丗丆上丁七(StorePromotionConfig 丌丑丛与不丙丟不与, 丝丒万上且丅与丙万 丞丟丕专且丅丐丑丁, OfferModule 丄丛丕丆丕七上丏丂, 丈丌不丟丟万丌上世 专专丒世丆丆丟丂丛) { }

	[CompilerGenerated]
	public override 丈丌不丟丟万丌上世 丁丂东万丛丆下三丏() { }

	[CompilerGenerated]
	public override OfferModule 丁丘且丌万丞丒丂丝() { }

	[CompilerGenerated]
	public override string 七丁七且丏且丛丙丙() { }

	[CompilerGenerated]
	private void 丈世丂下丏业丕丛丛(string value) { }

	[CompilerGenerated]
	private void 不丞一丗丒一丞世丛(OfferModule value) { }

	internal string 丏丏丞丝上丌丑东丁() { }

	[CompilerGenerated]
	private void 专丈一丕丝丗丝丗万(丈丌不丟丟万丌上世 丞丟丙丅下万丒丙七) { }

}
