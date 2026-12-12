namespace Rilisoft;

public class GameEventChestData
{
	[JsonProperty(PropertyName = "gci", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public List<Int32> generateChestsIntervals; //Field offset: 0x10
	[JsonConverter(typeof(世七丟丘丙丞丒丞丝))]
	[JsonProperty(PropertyName = "ei", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丑丑丗丂丝丗丕三专 _excludeItemsAmount; //Field offset: 0x18
	[JsonConverter(typeof(世七丟丘丙丞丒丞丝))]
	[JsonProperty(PropertyName = "bet", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丑丑丗丂丝丗丕三专 _gemsBet; //Field offset: 0x20
	[JsonProperty(PropertyName = "bi", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public string BindedItem; //Field offset: 0x28
	[JsonConverter(typeof(丏丝且三与东丆丏万))]
	[JsonProperty(PropertyName = "bip", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	[SerializeField]
	internal 上丕丂业丈丐七丆上 BindedItemParams; //Field offset: 0x30
	[JsonProperty(PropertyName = "ci", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public int ChestId; //Field offset: 0x70
	[JsonIgnore]
	private Nullable<Int32> _configChestId; //Field offset: 0x74
	[JsonProperty(PropertyName = "dc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public string DefaultItemColor; //Field offset: 0x80
	[JsonProperty(PropertyName = "cend", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public Nullable<DateTime> End; //Field offset: 0x88
	[JsonIgnore]
	public string EventId; //Field offset: 0x98
	[JsonProperty(PropertyName = "fsi", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丑丑丗丂丝丗丕三专 FreeSpinIntervalInt; //Field offset: 0xA0
	[JsonProperty(PropertyName = "fdq", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public int FullDropQueueLength; //Field offset: 0xA8
	[JsonProperty(PropertyName = "cont", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public List<GameEventItemContainerData> ItemContainers; //Field offset: 0xB0
	[JsonProperty(PropertyName = "ls", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public int LapSize; //Field offset: 0xB8
	[JsonProperty(PropertyName = "llr", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public GameEventItemData LastLapReward; //Field offset: 0xC0
	[JsonConverter(typeof(丏且丝丛下丒下丏万))]
	[JsonProperty(PropertyName = "sp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丘丒七万丁丅下且丆 OpenPrice; //Field offset: 0xC8
	[JsonProperty(PropertyName = "op", ItemConverterType = typeof(丂丛丈丌丅丙丌丂丈), DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public List<GameEventChestPriceContainer> OpenPrices; //Field offset: 0xD0
	[JsonIgnore]
	public List<Int32> ResetIntervals; //Field offset: 0xD8
	[JsonConverter(typeof(丂丛丈丌丅丙丌丂丈))]
	[JsonProperty(PropertyName = "rp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public GameEventChestPriceContainer ResetPrice; //Field offset: 0xE0
	[JsonIgnore]
	public SpinRule SpinRule; //Field offset: 0xE8
	[JsonProperty(PropertyName = "csrt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public Nullable<DateTime> Start; //Field offset: 0xF0
	[JsonProperty(PropertyName = "os", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public int ToOpenSpins; //Field offset: 0x100
	[JsonProperty(PropertyName = "p", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public int ToSuperChestPoints; //Field offset: 0x104
	[JsonProperty(PropertyName = "pity_opens", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public int PityOpens; //Field offset: 0x108
	[JsonProperty(PropertyName = "pity_fallback_pool_id", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public string PityFallbackPoolId; //Field offset: 0x110
	[JsonProperty(PropertyName = "v", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public string ViewType; //Field offset: 0x118
	[JsonConverter(typeof(丏且丝丛下丒下丏万))]
	[JsonProperty(PropertyName = "betp", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丘丒七万丁丅下且丆 Bet; //Field offset: 0x120

	[JsonIgnore]
	public int ConfigChestId
	{
		 get { } //Length: 85
		 set { } //Length: 91
	}

	[JsonIgnore]
	public int ExcludeItemsAmount
	{
		 get { } //Length: 11
		 set { } //Length: 69
	}

	[JsonIgnore]
	public Nullable<TimeSpan> FreeSpinInterval
	{
		 get { } //Length: 223
	}

	[JsonIgnore]
	public int GemsBet
	{
		 get { } //Length: 11
		 set { } //Length: 69
	}

	public GameEventChestData() { }

	public int get_ConfigChestId() { }

	public int get_ExcludeItemsAmount() { }

	public Nullable<TimeSpan> get_FreeSpinInterval() { }

	public int get_GemsBet() { }

	public void set_ConfigChestId(int 丞丟丙丅下万丒丙七) { }

	public void set_ExcludeItemsAmount(int 丞丟丙丅下万丒丙七) { }

	public void set_GemsBet(int 丞丟丙丅下万丒丙七) { }

	public GameEventChestData 上丑专丑丛丂丟专七(int 丞丗丐丅世七丟东丐) { }

}
