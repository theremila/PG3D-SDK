//Type is in global namespace

public class PlaceableItemSettings
{
	internal enum 丈丟东丄丒丛与丁丑 : int
	{
		GameObject = 0,
		Material = 1,
	}

	internal enum 丒丁与丏丗世丐丁东 : int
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
	public 丒丁与丏丗世丐丁东 itemType; //Field offset: 0x40
	[JsonProperty("cs")]
	public SquareFieldCellSize cellSize; //Field offset: 0x44
	[JsonProperty("ip")]
	public List<丈东万丌与与一丞业> infoProreties; //Field offset: 0x48
	[JsonProperty("se")]
	public List<不上丗丞七丟丛万丄> inShopEffects; //Field offset: 0x50
	[JsonProperty("n")]
	public string name; //Field offset: 0x58
	public PlaceableItemSettingsSO so; //Field offset: 0x60
	[JsonProperty("sd")]
	public bool showDirection; //Field offset: 0x68
	[JsonProperty("mf")]
	public bool moveableInFortField; //Field offset: 0x69
	[JsonProperty("ut")]
	public 丈丟东丄丒丛与丁丑 uploadItemType; //Field offset: 0x6C
	[JsonProperty("un")]
	public List<String> uploadItemNames; //Field offset: 0x70
	[JsonIgnore]
	private Nullable<Boolean> _isUnknown; //Field offset: 0x78

	[JsonIgnore]
	private 万不丞业丙丙业丛且 _buildingSettings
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
	internal 丛专丛丐丒丝丛三一 ClanDivision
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

	internal 七丈丂专丐丒丄专东 PurchasePrice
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
	internal 丁丕三丟业丟七专不 RewardPoints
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
	internal 丁丕三丟业丟七专不 UpgradeCards
	{
		internal get { } //Length: 30
	}

	[JsonIgnore]
	internal int UpgradeTime
	{
		internal get { } //Length: 449
	}

	public PlaceableItemSettings() { }

	private 万不丞业丙丙业丛且 get__buildingSettings() { }

	private PlaceableItemProperties get__properties() { }

	private Upgrade get__upgradeProperties() { }

	public string get_CategoryLocalizeName() { }

	public string get_CategoryName() { }

	internal 丛专丛丐丒丝丛三一 get_ClanDivision() { }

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

	internal 七丈丂专丐丒丄专东 get_PurchasePrice() { }

	internal float get_Radius() { }

	public bool get_Removable() { }

	internal 丁丕三丟业丟七专不 get_RewardPoints() { }

	internal float get_SortingWeight() { }

	internal float get_Speed() { }

	public string get_SubategoryLocalizeName() { }

	public string get_SubcategoryName() { }

	public string get_SupercategoryName() { }

	public bool get_Unique() { }

	internal int get_Upgrade() { }

	internal 丁丕三丟业丟七专不 get_UpgradeCards() { }

	internal int get_UpgradeTime() { }

	public void set_Id(string 丞丟丟上七丗不下丐) { }

	internal 丅三业与专万丌丒专 一世丛业丙丄丄世上() { }

	public string 丁与下丙丗与丌丐丗() { }

	public Texture 丄丕丑丏东丞丘东丞() { }

	internal 丅三业与专万丌丒专 丌丝世丝三丆万丈丞() { }

	public int 与丂丕丛且下丂丟不(int 不丄上万丝丒丗丁丁) { }

	internal 丅三业与专万丌丒专 丐专丑丛与丝业丄丑() { }

	public string 丕丞万且万万世丒丘() { }

	internal 丄丙丆丅丐丄丛丛上 丘丐丘丏丞丕丙丁三() { }

	public int 东丆丁丁丟万丌丆东() { }

	internal int 丞丟丂下丐丞不丝下(int 七丈且一下丐且东丂) { }

}
