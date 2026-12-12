//Type is in global namespace

public class ClanItem
{
	private 丅专丈万七丝下东专<Texture> _backgroundTexture; //Field offset: 0x10
	[SerializeField]
	private int _count; //Field offset: 0x18
	[SerializeField]
	private string _id; //Field offset: 0x20
	private 丅专丈万七丝下东专<ItemRarity> _rarity; //Field offset: 0x28
	[SerializeField]
	private int _sortOrder; //Field offset: 0x30
	private 丅专丈万七丝下东专<Texture> _texture; //Field offset: 0x38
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

	public ClanItem(ClanItemType 丐丄丈业丆七丆不丕, string 三丄丛丛丌丂三丂丏, int 丗丟世下不不丂丄丁 = 1, int 丆丁东丅丐一丙丝丟 = 0) { }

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

	public void set_Count(int 丞丟丙丅下万丒丙七) { }

	public virtual string ToString() { }

	[CompilerGenerated]
	private Texture 丄丐丘丕专丙丟业丟() { }

	[CompilerGenerated]
	private ItemRarity 上丗三七业下不七丘() { }

	private static Texture 与丐丟丄丞丑世丑上(ClanItem 万丙且丕丑丛丕下下) { }

	[CompilerGenerated]
	private Texture 专下专下丌丄业专丂() { }

	private static ItemRarity 且三与丒丏丆丆丙世(ClanItem 万丙且丕丑丛丕下下) { }

	private static Texture 丝丌丒与丟丛东上丕(ClanItem 万丙且丕丑丛丕下下) { }

}
