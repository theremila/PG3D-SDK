namespace Rilisoft;

[JsonConverter(typeof(丄上丘丐丙与丟丐丆))]
public class OfferItem : ICloneable, IEquatable<OfferItem>, ISerializationCallbackReceiver, 丁东七丁七丘丌三丛
{
	internal static List<OfferItem> _itemsPool; //Field offset: 0x0
	[SerializeField]
	private string _uniqueId; //Field offset: 0x10
	private Nullable<丑丑丗丂丝丗丕三专> _priceInGems; //Field offset: 0x18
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
	private 丑丑丗丂丝丗丕三专 _countContainer; //Field offset: 0x58
	private 丘丒七万丁丅下且丆 _price; //Field offset: 0x60
	private 上丕丂业丈丐七丆上 _itemParams; //Field offset: 0x68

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

	internal 上丕丂业丈丐七丆上 ItemParams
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

	internal 丘丒七万丁丅下且丆 PriceOfThisItem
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

	public OfferItem(string 丁丅七专东上丗丁与) { }

	private OfferItem(丝丁上丝丕万与一丅 丏丌丒七丌不世专丛) { }

	internal OfferItem(int 东三丑丗丟丟丑丘与) { }

	internal OfferItem(OfferItemType 丞三万丂三世丐丞上, string 丂不七丄世万丁丆世, int 丙世丟且世七丕丟与 = 1) { }

	internal OfferItem(丟七世丄一世一丘上 万丙且丕丑丛丕下下) { }

	public override object Clone() { }

	public override bool Equals(OfferItem 丙丁不下下丅东丄三) { }

	public virtual bool Equals(object 丕世上丌丆丌丑丆且) { }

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

	internal 上丕丂业丈丐七丆上 get_ItemParams() { }

	internal Texture get_MiddleTexture() { }

	internal string get_Name() { }

	internal string get_NameDefault() { }

	internal int get_PartsExists() { }

	internal int get_PartsLeft() { }

	internal int get_PriceInGems() { }

	internal 丘丒七万丁丅下且丆 get_PriceOfThisItem() { }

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

	internal void set_Count(int 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void set_Id(string 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void set_TemporaryWeaponId(int 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	private void set_Type(OfferItemType 丞丟丙丅下万丒丙七) { }

	public virtual string ToString() { }

	internal OfferItem 丈不万丟东专丟业丒(OfferItemType 丐丄丈业丆七丆不丕, string 三丄丛丛丌丂三丂丏, int 丙世丟且世七丕丟与 = 1) { }

	private OfferItem 丈不万丟东专丟业丒(丝丁上丝丕万与一丅 丏丌丒七丌不世专丛) { }

	internal T 丐一丛与丞丈七万上() { }

	internal decimal 丑丞丞丟丙东丘丗业() { }

	internal 上丕丂业丈丐七丆上 专丝丗丞丅一丐丞丙() { }

	internal static void 丗丞丄丝丝丞丌丅不(OfferItem 万丙且丕丑丛丕下下) { }

	internal static List<OfferItem> 且丐一三一东不丘三(string 丁丅七专东上丗丁与, char 丂丁丕丌一且丁丂东 = ,) { }

	internal void 世与丘丑七且三丈丏() { }

	internal static OfferItem 丙万东七丌丅下丞丞(OfferItemType 丐丄丈业丆七丆不丕, string 三丄丛丛丌丂三丂丏, int 丗丟世下不不丂丄丁) { }

	internal static OfferItem 丙万东七丌丅下丞丞(int 东三丑丗丟丟丑丘与, int 丗丟世下不不丂丄丁) { }

	internal static OfferItem 丙万东七丌丅下丞丞(string 丁丅七专东上丗丁与) { }

	private static string 丞丏丂丄丌专丕丘丏(OfferItem 万丙且丕丑丛丕下下) { }

	internal static OfferItem 丟万丞丙丄丄丑丌丙(string 丁丅七专东上丗丁与) { }

}
