//Type is in global namespace

public class PlaceableItemSettings
{
	internal enum 不丂丕七丁一丐丘丘 : int
	{
		None = 0,
		ClanFort_Defence = 1,
		ClanFort_Building = 2,
		ClanFort_Decoration = 3,
		ClanTank_Engine = 4,
		ClanTank_MainGun = 5,
		ClanTank_Turret = 6,
		ClanTank_Gadget = 7,
		ClanTank_Decoration = 8,
	}

	internal enum 与东丗丘丟业万不三 : int
	{
		GameObject = 0,
		Material = 1,
	}

	private const string CATEGORY_NAME_DECORATION; //Field offset: 0x0
	private const string SUBCATEGORY_NAME_FORT_GUARD; //Field offset: 0x0
	[JsonProperty("sp")]
	public string supercategory; //Field offset: 0x10
	[JsonProperty("ca")]
	public string category; //Field offset: 0x18
	[JsonProperty("sb")]
	public string subcategory; //Field offset: 0x20
	[JsonProperty("ic")]
	public string iconName; //Field offset: 0x28
	[JsonProperty("nk")]
	public string nameLocalizationKey; //Field offset: 0x30
	[JsonProperty("dk")]
	public string descriptionLocalizationKey; //Field offset: 0x38
	[JsonProperty("tp")]
	public 不丂丕七丁一丐丘丘 itemType; //Field offset: 0x40
	[JsonProperty("cs")]
	public SquareFieldCellSize cellSize; //Field offset: 0x44
	[JsonProperty("ip")]
	public List<世一且专丒丑丌丒与> infoProreties; //Field offset: 0x48
	[JsonProperty("se")]
	public List<丑不七丐万三业七丟> inShopEffects; //Field offset: 0x50
	[JsonProperty("n")]
	public string name; //Field offset: 0x58
	public PlaceableItemSettingsSO so; //Field offset: 0x60
	[JsonProperty("sd")]
	public bool showDirection; //Field offset: 0x68
	[JsonProperty("mf")]
	public bool moveableInFortField; //Field offset: 0x69
	[JsonProperty("ut")]
	public 与东丗丘丟业万不三 uploadItemType; //Field offset: 0x6C
	[JsonProperty("un")]
	public List<String> uploadItemNames; //Field offset: 0x70
	[JsonIgnore]
	private Nullable<Boolean> _isUnknown; //Field offset: 0x78

	[JsonIgnore]
	private 一七丝业丈一丟丆丁 _buildingSettings
	{
		private get { } //Length: 46
	}

	[JsonIgnore]
	private PlaceableItemProperties _properties
	{
		private get { } //Length: 95
	}

	[JsonIgnore]
	private Upgrade _upgradeProperties
	{
		private get { } //Length: 504
	}

	[JsonIgnore]
	public string CategoryLocalizeName
	{
		 get { } //Length: 135
	}

	[JsonIgnore]
	public string CategoryName
	{
		 get { } //Length: 156
	}

	[JsonIgnore]
	internal 与丟专丟丑丘丂上丆 ClanDivision
	{
		internal get { } //Length: 104
	}

	internal float Cooldown
	{
		internal get { } //Length: 71
	}

	internal float Damage
	{
		internal get { } //Length: 297
	}

	internal float DamagePerSecond
	{
		internal get { } //Length: 297
	}

	internal float Durability
	{
		internal get { } //Length: 297
	}

	[JsonIgnore]
	internal int Energy
	{
		internal get { } //Length: 111
	}

	[JsonIgnore]
	internal float HealthMonster
	{
		internal get { } //Length: 762
	}

	public string Id
	{
		 get { } //Length: 129
		 set { } //Length: 148
	}

	[JsonIgnore]
	internal int Index
	{
		internal get { } //Length: 35
	}

	[JsonIgnore]
	internal bool IsDecoration
	{
		internal get { } //Length: 102
	}

	[JsonIgnore]
	internal bool IsGuard
	{
		internal get { } //Length: 80
	}

	[JsonIgnore]
	internal bool IsKnownResources
	{
		internal get { } //Length: 286
	}

	[JsonIgnore]
	internal bool IsPurchased
	{
		internal get { } //Length: 208
	}

	internal bool IsUnknown
	{
		internal get { } //Length: 217
	}

	internal bool IsUpgradable
	{
		internal get { } //Length: 105
	}

	[JsonIgnore]
	internal ItemRarity ItemRarity
	{
		internal get { } //Length: 104
	}

	[JsonIgnore]
	public Texture ItemTexure
	{
		 get { } //Length: 124
	}

	[JsonIgnore]
	internal int MaxUpgrade
	{
		internal get { } //Length: 147
	}

	[JsonIgnore]
	internal int NextNextUpRewardPoints
	{
		internal get { } //Length: 340
	}

	[JsonIgnore]
	internal float NextUpDamage
	{
		internal get { } //Length: 317
	}

	internal float NextUpDamagePerSecond
	{
		internal get { } //Length: 317
	}

	[JsonIgnore]
	internal float NextUpDurability
	{
		internal get { } //Length: 317
	}

	[JsonIgnore]
	public int NextUpPower
	{
		 get { } //Length: 340
	}

	[JsonIgnore]
	internal int NextUpRewardPoints
	{
		internal get { } //Length: 340
	}

	[JsonIgnore]
	public bool Placeable
	{
		 get { } //Length: 166
	}

	[JsonIgnore]
	public int Power
	{
		 get { } //Length: 36
	}

	internal 丘丒七万丁丅下且丆 PurchasePrice
	{
		internal get { } //Length: 513
	}

	[JsonIgnore]
	internal float Radius
	{
		internal get { } //Length: 71
	}

	[JsonIgnore]
	public bool Removable
	{
		 get { } //Length: 22
	}

	[JsonIgnore]
	internal 丑丑丗丂丝丗丕三专 RewardPoints
	{
		internal get { } //Length: 30
	}

	[JsonIgnore]
	internal float SortingWeight
	{
		internal get { } //Length: 106
	}

	[JsonIgnore]
	internal float Speed
	{
		internal get { } //Length: 71
	}

	[JsonIgnore]
	public string SubategoryLocalizeName
	{
		 get { } //Length: 135
	}

	[JsonIgnore]
	public string SubcategoryName
	{
		 get { } //Length: 156
	}

	[JsonIgnore]
	public string SupercategoryName
	{
		 get { } //Length: 5
	}

	[JsonIgnore]
	public bool Unique
	{
		 get { } //Length: 71
	}

	[JsonIgnore]
	internal int Upgrade
	{
		internal get { } //Length: 35
	}

	[JsonIgnore]
	internal 丑丑丗丂丝丗丕三专 UpgradeCards
	{
		internal get { } //Length: 30
	}

	[JsonIgnore]
	internal int UpgradeTime
	{
		internal get { } //Length: 449
	}

	public PlaceableItemSettings() { }

	private 一七丝业丈一丟丆丁 get__buildingSettings() { }

	private PlaceableItemProperties get__properties() { }

	private Upgrade get__upgradeProperties() { }

	public string get_CategoryLocalizeName() { }

	public string get_CategoryName() { }

	internal 与丟专丟丑丘丂上丆 get_ClanDivision() { }

	internal float get_Cooldown() { }

	internal float get_Damage() { }

	internal float get_DamagePerSecond() { }

	internal float get_Durability() { }

	internal int get_Energy() { }

	internal float get_HealthMonster() { }

	public string get_Id() { }

	internal int get_Index() { }

	internal bool get_IsDecoration() { }

	internal bool get_IsGuard() { }

	internal bool get_IsKnownResources() { }

	internal bool get_IsPurchased() { }

	internal bool get_IsUnknown() { }

	internal bool get_IsUpgradable() { }

	internal ItemRarity get_ItemRarity() { }

	public Texture get_ItemTexure() { }

	internal int get_MaxUpgrade() { }

	internal int get_NextNextUpRewardPoints() { }

	internal float get_NextUpDamage() { }

	internal float get_NextUpDamagePerSecond() { }

	internal float get_NextUpDurability() { }

	public int get_NextUpPower() { }

	internal int get_NextUpRewardPoints() { }

	public bool get_Placeable() { }

	public int get_Power() { }

	internal 丘丒七万丁丅下且丆 get_PurchasePrice() { }

	internal float get_Radius() { }

	public bool get_Removable() { }

	internal 丑丑丗丂丝丗丕三专 get_RewardPoints() { }

	internal float get_SortingWeight() { }

	internal float get_Speed() { }

	public string get_SubategoryLocalizeName() { }

	public string get_SubcategoryName() { }

	public string get_SupercategoryName() { }

	public bool get_Unique() { }

	internal int get_Upgrade() { }

	internal 丑丑丗丂丝丗丕三专 get_UpgradeCards() { }

	internal int get_UpgradeTime() { }

	public void set_Id(string 丞丟丙丅下万丒丙七) { }

	internal 丕丅丒丄世七丂丅丕 七丘下七丗七丝丘丑() { }

	public string 下上丞万丕七丘业丆() { }

	public Texture 丌丆丐丟丐世专专丅() { }

	public string 丐丁业丕丄丏三丈丆() { }

	internal 三不丌丅且丅丁且七 丑丁丅丌丗丏上三业() { }

	public int 世丄与七且丗丌万业(int 业丑世丆丐丗丄丒丑) { }

	internal int 业三上丅万三丑七下(int 丑丛丂丁丂丕丙且丌) { }

	internal 三不丌丅且丅丁且七 业丘丌不丈专业业丕() { }

	public int 业丟丂丘上丆丏丐丂() { }

	internal 三不丌丅且丅丁且七 丞丏丙丐丐丌且世东() { }

}
