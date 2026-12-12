namespace PGCompany;

internal class ClanLootBoxData
{
	public class DivisionConfig
	{
		[JsonProperty("cmin")]
		internal 丑丑丗丂丝丗丕三专 CurrencyMin; //Field offset: 0x10
		[JsonProperty("cmax")]
		internal 丑丑丗丂丝丗丕三专 CurrencyMax; //Field offset: 0x18
		[JsonProperty("p")]
		internal 丑丑丗丂丝丗丕三专 Points; //Field offset: 0x20
		[JsonProperty("ci")]
		internal string CurrencyId; //Field offset: 0x28
		[JsonProperty("cpr")]
		internal double CurrencyProbability; //Field offset: 0x30
		[JsonProperty("ms")]
		internal int ModuleSettings; //Field offset: 0x38
		[JsonProperty("cs")]
		internal Dictionary<ItemRarity, Int32> CardChanceSettings; //Field offset: 0x40
		[JsonProperty("crs")]
		internal Dictionary<ItemRarity, Dictionary`2<ItemRarity, Single>> CardRatioSettings; //Field offset: 0x48
		[JsonProperty("ccc")]
		internal Dictionary<ItemRarity, Single> CardCoefSettings; //Field offset: 0x50
		[JsonProperty("cc")]
		internal Dictionary<ItemRarity, Int32> CardCountSettings; //Field offset: 0x58
		[JsonProperty("wl")]
		internal List<String> Weapons; //Field offset: 0x60
		[JsonProperty("ws")]
		internal Dictionary<ItemRarity, Int32> WeaponChanceSettings; //Field offset: 0x68
		[JsonProperty("wd")]
		internal Dictionary<ItemRarity, Int32> WeaponDetailsSettings; //Field offset: 0x70
		[JsonProperty("gl")]
		internal List<String> Gadgets; //Field offset: 0x78
		[JsonProperty("gc")]
		internal Dictionary<ItemRarity, Int32> GadgetChanceSettings; //Field offset: 0x80
		[JsonProperty("gd")]
		internal Dictionary<ItemRarity, Int32> GadgetDetailsSettings; //Field offset: 0x88

		public DivisionConfig() { }

	}

	[JsonProperty("id")]
	internal string Id; //Field offset: 0x10
	[JsonProperty("sid")]
	private 丑丑丗丂丝丗丕三专 _indexContainer; //Field offset: 0x18
	[JsonProperty("t")]
	internal 与丆丂丆丝丌丞丗丑 Type; //Field offset: 0x20
	[JsonProperty("sc")]
	internal Dictionary<且丑丙丘与专上丟丘, Int32> Slots; //Field offset: 0x28
	[JsonProperty("dc")]
	internal Dictionary<Int32, DivisionConfig> Divisions; //Field offset: 0x30

	internal int Index
	{
		internal get { } //Length: 11
		internal set { } //Length: 30
	}

	public ClanLootBoxData() { }

	internal int get_Index() { }

	internal void set_Index(int 丞丟丙丅下万丒丙七) { }

	internal DivisionConfig 丕与丂业万丂丆与丁(int 丗丏丏丛丈丞东丅万) { }

}
