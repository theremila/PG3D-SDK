//Type is in global namespace

public class ClanItem
{
	private 世丟七丐丕上专万丘<Texture> _backgroundTexture; //Field offset: 0x10
	[SerializeField]
	private int _count; //Field offset: 0x18
	[SerializeField]
	private string _id; //Field offset: 0x20
	private 世丟七丐丕上专万丘<ItemRarity> _rarity; //Field offset: 0x28
	[SerializeField]
	private int _sortOrder; //Field offset: 0x30
	private 世丟七丐丕上专万丘<Texture> _texture; //Field offset: 0x38
	[SerializeField]
	private ClanItemType _type; //Field offset: 0x40
	private bool _isDefaultItem; //Field offset: 0x44

	public Texture BackgroundTexture
	{
		 get { } //Length: 68
	}

	public int Count
	{
		 get { } //Length: 4
		 set { } //Length: 4
	}

	public string Id
	{
		 get { } //Length: 5
	}

	public bool IsCrafted
	{
		 get { } //Length: 100
	}

	public bool IsDefault
	{
		 get { } //Length: 5
	}

	public string LocalizedName
	{
		 get { } //Length: 596
	}

	internal ItemRarity Rarity
	{
		internal get { } //Length: 68
	}

	public int SortOrder
	{
		 get { } //Length: 4
	}

	public Texture Texture
	{
		 get { } //Length: 68
	}

	public ClanItemType Type
	{
		 get { } //Length: 4
	}

	public ClanItem() { }

	public ClanItem(ClanItemType 专万丁丌且丌万丟丘, string 丟丝万丏丟丑丈丗业, int 且丌丑丟丟一世不丙 = 1, int 丕丆丐丟专一丆丁丄 = 0) { }

	public Texture get_BackgroundTexture() { }

	public int get_Count() { }

	public string get_Id() { }

	public bool get_IsCrafted() { }

	public bool get_IsDefault() { }

	public string get_LocalizedName() { }

	internal ItemRarity get_Rarity() { }

	public int get_SortOrder() { }

	public Texture get_Texture() { }

	public ClanItemType get_Type() { }

	public void set_Count(int 丞丟丟上七丗不下丐) { }

	public virtual string ToString() { }

	private static Texture 丂丑丝丒丂丕丕世专(ClanItem 世丅丐丆丘业丂丒丂) { }

	[CompilerGenerated]
	private Texture 上丝丅丄万丑丞丄三() { }

	[CompilerGenerated]
	private ItemRarity 下丈丘东世专世万丙() { }

	[CompilerGenerated]
	private Texture 与不专不专丙一三世() { }

	private static Texture 与丞丄上丏与丂丅丙(ClanItem 世丅丐丆丘业丂丒丂) { }

	private static ItemRarity 丒七丏且东上七丛丐(ClanItem 世丅丐丆丘业丂丒丂) { }

}
