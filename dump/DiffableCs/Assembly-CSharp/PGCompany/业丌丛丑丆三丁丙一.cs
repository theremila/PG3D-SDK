namespace PGCompany;

[JsonObject(MemberSerialization::OptIn (1))]
internal class 业丌丛丑丆三丁丙一
{
	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty(PropertyName = "type", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 七万业专与丑丙丐与 Type; //Field offset: 0x10
	[JsonProperty(PropertyName = "ii", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal int ItemIndex; //Field offset: 0x14
	[JsonProperty(PropertyName = "itemid", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string ItemId; //Field offset: 0x18
	[JsonProperty(PropertyName = "clanstoretab", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal ClanStoreTab ClanStoreTab; //Field offset: 0x20
	[DefaultValue(CategoryNames::None (9990000))]
	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty(PropertyName = "itemcategory", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal CategoryNames ItemCategory; //Field offset: 0x24
	[DefaultValue(CategoryNames::None (9990000))]
	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty(PropertyName = "shopcategory", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal CategoryNames ShopCategory; //Field offset: 0x28
	[DefaultValue(业与东丞七丛万且丝::None (100))]
	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty(PropertyName = "gamemode", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 业与东丞七丛万且丝 GameMode; //Field offset: 0x2C
	[DefaultValue(丌丂丙七丗一丙丐丝::None (0))]
	[JsonConverter(typeof(StringEnumConverter))]
	[JsonProperty(PropertyName = "gmg", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丌丂丙七丗一丙丐丝 GameModeGroup; //Field offset: 0x30
	[JsonProperty(PropertyName = "map", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string Map; //Field offset: 0x38
	[JsonProperty(PropertyName = "isbrawl", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	private 丁丕三丟业丟七专不 _isBrawl; //Field offset: 0x40
	[JsonProperty(PropertyName = "tobuywindow", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal bool ToBuyWindow; //Field offset: 0x48
	[JsonProperty(PropertyName = "section", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string Section; //Field offset: 0x50
	[JsonProperty(PropertyName = "storePromotion", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal 丌与丁丆丞丂下一丙 StorePromotion; //Field offset: 0x58
	[JsonProperty(PropertyName = "strParam", DefaultValueHandling = DefaultValueHandling::IgnoreAndPopulate (3))]
	internal string StrParam; //Field offset: 0x60
	internal long 东丆丗丑与东丅丐不; //Field offset: 0x68
	internal 丏丒专下东丂丟丗丄 丏丒专下东丂丟丗丄; //Field offset: 0x70
	internal 丈东下丙丆一丈上万 丈东下丙丆一丈上万; //Field offset: 0x78
	internal bool 丗丈丛与丏丐丂丏七; //Field offset: 0x80
	internal string 一丏丏丝丏丌业丟丘; //Field offset: 0x88
	internal bool 三与丄且上丕丒不丗; //Field offset: 0x90
	internal bool 丂丘丁丂丙丞不丈丆; //Field offset: 0x91
	internal bool 丒丄下丂七三丄丒丈; //Field offset: 0x92
	internal 丛东丆丈东丞丄丛不 丛东丆丈东丞丄丛不; //Field offset: 0x98
	internal 丄一丆丞万且丞万丁 丄一丆丞万且丞万丁; //Field offset: 0xA0
	internal 丁丕三丟业丟七专不 东丈丄三丏丄丌丞与; //Field offset: 0xA8
	internal Transform 丗业丑三世丂丆世上; //Field offset: 0xB0
	internal int 丌丏七世丄万三丕世; //Field offset: 0xB8
	internal string 上丙丑丑业万不业丟; //Field offset: 0xC0
	internal string 七丂下丁丌世丂丗丅; //Field offset: 0xC8

	[JsonIgnore]
	internal bool 丂丁丛丐丌与丌丞一
	{
		internal get { } //Length: 85
		internal set { } //Length: 99
	}

	public 业丌丛丑丆三丁丙一() { }

	internal void 丈业丈且三下专一不(bool 丞丟丟上七丗不下丐) { }

	internal bool 丕专上世丌丕丒专丂() { }

}
