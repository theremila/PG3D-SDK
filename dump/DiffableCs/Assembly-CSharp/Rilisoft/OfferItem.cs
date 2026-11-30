namespace Rilisoft;

[JsonConverter(typeof(丆丘下不东丝丏丅丂))]
public class OfferItem : ICloneable, IEquatable<OfferItem>, ISerializationCallbackReceiver, 丌专丅下丅丄业丞丄
{
	internal static List<OfferItem> _itemsPool; //Field offset: 0x0
	[SerializeField]
	private string _uniqueId; //Field offset: 0x10
	private Nullable<丁丕三丟业丟七专不> _priceInGems; //Field offset: 0x18
	private ItemRecord _record; //Field offset: 0x28
	private Nullable<ItemRarity> _rarity; //Field offset: 0x30
	private Nullable<Boolean> _stackable; //Field offset: 0x38
	[CompilerGenerated]
	private OfferItemType <Type>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private string <Id>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private int <TemporaryWeaponId>k__BackingField; //Field offset: 0x48
	private Nullable<Boolean> _isKnownItem; //Field offset: 0x4C
	private Nullable<CategoryNames> _category; //Field offset: 0x50
	private 丁丕三丟业丟七专不 _countContainer; //Field offset: 0x58
	private 七丈丂专丐丒丄专东 _price; //Field offset: 0x60
	private 丂七丙丟丛东丄丑丑 _itemParams; //Field offset: 0x68

	internal Nullable<CategoryNames> Category
	{
		internal get { } //Length: 180
	}

	internal int Count
	{
		internal get { } //Length: 11
		internal set { } //Length: 178
	}

	internal string Description
	{
		internal get { } //Length: 73
	}

	internal Texture Icon
	{
		internal get { } //Length: 461
	}

	internal string Id
	{
		[CompilerGenerated]
		internal get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal bool IsEquipment
	{
		internal get { } //Length: 497
	}

	internal bool IsExists
	{
		internal get { } //Length: 73
	}

	internal bool IsKnownItem
	{
		internal get { } //Length: 167
	}

	internal bool IsStackable
	{
		internal get { } //Length: 371
	}

	internal bool IsUniqueTypeItem
	{
		internal get { } //Length: 108
	}

	internal 丂七丙丟丛东丄丑丑 ItemParams
	{
		internal get { } //Length: 211
	}

	internal Texture MiddleTexture
	{
		internal get { } //Length: 473
	}

	internal string Name
	{
		internal get { } //Length: 73
	}

	internal string NameDefault
	{
		internal get { } //Length: 73
	}

	internal int PartsExists
	{
		internal get { } //Length: 73
	}

	internal int PartsLeft
	{
		internal get { } //Length: 73
	}

	internal int PriceInGems
	{
		internal get { } //Length: 454
	}

	internal 七丈丂专丐丒丄专东 PriceOfThisItem
	{
		internal get { } //Length: 284
	}

	internal Nullable<ItemRarity> Rarity
	{
		internal get { } //Length: 375
	}

	internal string ReadableCount
	{
		internal get { } //Length: 73
	}

	internal ItemRecord Record
	{
		internal get { } //Length: 115
	}

	internal Texture SimpleTexture
	{
		internal get { } //Length: 76
	}

	internal int TemporaryWeaponId
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	internal Texture Texture
	{
		internal get { } //Length: 76
	}

	internal int TotalPartsCount
	{
		internal get { } //Length: 73
	}

	internal OfferItemType Type
	{
		[CompilerGenerated]
		internal get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public string UniqueId
	{
		 get { } //Length: 5
	}

	private static OfferItem() { }

	internal OfferItem() { }

	public OfferItem(string 丛丁且不丏丑七丛丁) { }

	private OfferItem(下专七与丂丝丟丐世 丐一东丐丁不不丅丗) { }

	internal OfferItem(int 丏丛七专三丕丆世一) { }

	internal OfferItem(OfferItemType 丄业丒丕丅不与丝与, string 丟东不万上不丌丆且, int 丏下三世不丝丂丌丆 = 1) { }

	internal OfferItem(丆东丛万七一丗与七 世丅丐丆丘业丂丒丂) { }

	public override object Clone() { }

	public override bool Equals(OfferItem 东丙丘丘万七且专丗) { }

	public virtual bool Equals(object 且丄丐丄丒丌东丙万) { }

	internal Nullable<CategoryNames> get_Category() { }

	internal int get_Count() { }

	internal string get_Description() { }

	internal Texture get_Icon() { }

	[CompilerGenerated]
	internal string get_Id() { }

	internal bool get_IsEquipment() { }

	internal bool get_IsExists() { }

	internal bool get_IsKnownItem() { }

	internal bool get_IsStackable() { }

	internal bool get_IsUniqueTypeItem() { }

	internal 丂七丙丟丛东丄丑丑 get_ItemParams() { }

	internal Texture get_MiddleTexture() { }

	internal string get_Name() { }

	internal string get_NameDefault() { }

	internal int get_PartsExists() { }

	internal int get_PartsLeft() { }

	internal int get_PriceInGems() { }

	internal 七丈丂专丐丒丄专东 get_PriceOfThisItem() { }

	internal Nullable<ItemRarity> get_Rarity() { }

	internal string get_ReadableCount() { }

	internal ItemRecord get_Record() { }

	internal Texture get_SimpleTexture() { }

	[CompilerGenerated]
	internal int get_TemporaryWeaponId() { }

	internal Texture get_Texture() { }

	internal int get_TotalPartsCount() { }

	[CompilerGenerated]
	internal OfferItemType get_Type() { }

	public string get_UniqueId() { }

	public virtual int GetHashCode() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	internal void set_Count(int 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void set_Id(string 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void set_TemporaryWeaponId(int 丞丟丟上七丗不下丐) { }

	[CompilerGenerated]
	private void set_Type(OfferItemType 丞丟丟上七丗不下丐) { }

	public virtual string ToString() { }

	internal void 万不丙下丄丒专丘丈() { }

	internal T 下专万丈三万丝丒与() { }

	internal OfferItem 不丆与丅丟丑七下丝(OfferItemType 专万丁丌且丌万丟丘, string 丟丝万丏丟丑丈丗业, int 丏下三世不丝丂丌丆 = 1) { }

	private OfferItem 不丆与丅丟丑七下丝(下专七与丂丝丟丐世 丐一东丐丁不不丅丗) { }

	internal static void 丑丐专不丛丁专丆丑(OfferItem 世丅丐丆丘业丂丒丂) { }

	internal static OfferItem 丗丛丏一三丒丙丞丄(OfferItemType 专万丁丌且丌万丟丘, string 丟丝万丏丟丑丈丗业, int 且丌丑丟丟一世不丙) { }

	internal static OfferItem 丗丛丏一三丒丙丞丄(int 丏丛七专三丕丆世一, int 且丌丑丟丟一世不丙) { }

	internal static OfferItem 丗丛丏一三丒丙丞丄(string 丛丁且不丏丑七丛丁) { }

	internal static OfferItem 且专丒丏三不且七七(string 丛丁且不丏丑七丛丁) { }

	private static string 世三业丙丝丌丛丕丝(OfferItem 世丅丐丆丘业丂丒丂) { }

	internal decimal 世且丒丝东专七不丙() { }

	internal 丂七丙丟丛东丄丑丑 业下丐丞丒丈丌丛与() { }

	internal static List<OfferItem> 东丁丝丐丟丗与丄世(string 丛丁且不丏丑七丛丁, char 丟七丏丕下一丏丁丌 = ,) { }

}
