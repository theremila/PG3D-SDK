namespace PGCompany.MainStore;

internal class 丛七丏业七丆上丂丂 : 丟丛一丂万一一世上, 专丈三万丛丄丞丑丁
{
	internal enum 丅丌丏业丂丑且世丗 : int
	{
		None = 0,
		Rarity = 1,
		FirstItemName = 2,
		SkinAndUpgrade = 3,
	}

	public 丅丌丏业丂丑且世丗 丙万丟丘且一丈丝七; //Field offset: 0xD0
	public string 七上丐丒万丗丐不丗; //Field offset: 0xD8
	public ItemRarity 丒不一七一世丈下与; //Field offset: 0xE0
	public OfferItem 业丞丘丅丝上丛丞丟; //Field offset: 0xE8
	public string 不丁丆丌丛丐下业丈; //Field offset: 0xF0
	[CompilerGenerated]
	private OfferModule <不丘丘丗与丗丁与丕>k__BackingField; //Field offset: 0xF8
	[CompilerGenerated]
	private string <丐下三且丏三丛丂丞>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private 丘丗一三下丕丐业丑 <丌丙丅丈丆丆东丐不>k__BackingField; //Field offset: 0x108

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
	public private override 丘丗一三下丕丐业丑 与丄上丅丈丂专丙且
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	internal 丛七丏业七丆上丂丂(StorePromotionConfig 丟丘丂丝丐万一丛丗, 丝丆丁丕丐一丆万丗 业不下丁丐万丌丗万, OfferModule 丏上丏不丏专丛三丄, 丘丗一三下丕丐业丑 丆七丐不丝下七七万) { }

	[CompilerGenerated]
	public override 丘丗一三下丕丐业丑 丅丅丌丟丘丁丘丕丗() { }

	internal string 丅且丐丟且丝丕丙三() { }

	[CompilerGenerated]
	public override OfferModule 三丅丈丆丟与丈且丄() { }

	[CompilerGenerated]
	public override string 下丂下一东丕业世丛() { }

	[CompilerGenerated]
	private void 下丗七专上不丗丏业(丘丗一三下丕丐业丑 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void 丗丟丁不丐丆丁丕三(OfferModule value) { }

	[CompilerGenerated]
	private void 丘一下业丟丄丙一七(string value) { }

}
