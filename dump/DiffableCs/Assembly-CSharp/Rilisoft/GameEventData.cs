namespace Rilisoft;

public class GameEventData
{
	[JsonProperty("ch")]
	public List<GameEventChestData> Chests; //Field offset: 0x10
	[JsonProperty("end")]
	public Nullable<DateTime> EndDate; //Field offset: 0x18
	[JsonProperty("eid")]
	public string EventId; //Field offset: 0x28
	[JsonProperty("ml")]
	public int MinimumLevel; //Field offset: 0x30
	[JsonProperty("gr")]
	public List<GameEventRewardData> Rewards; //Field offset: 0x38
	[JsonProperty(PropertyName = "sc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public int StartCurrency; //Field offset: 0x40
	[JsonProperty("srt")]
	public Nullable<DateTime> StartDate; //Field offset: 0x48
	[JsonIgnore]
	public GameEventType Type; //Field offset: 0x58
	[JsonProperty("ui")]
	public int UniqueId; //Field offset: 0x5C
	[JsonProperty("pp")]
	public List<GameCurrencyData> СurrencyPrices; //Field offset: 0x60
	[JsonConverter(typeof(下丑丕丈丘丁丕一三))]
	[JsonProperty(PropertyName = "br", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 七丈丂专丐丒丄专东 BloggerReward; //Field offset: 0x68
	[JsonConverter(typeof(东丝丛丞丄万丒丒下))]
	[JsonProperty(PropertyName = "pity_mode", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public 下东业与上丒业与一 PityMode; //Field offset: 0x70
	[JsonProperty(PropertyName = "pity_first_mark", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public int PityFirstMark; //Field offset: 0x74
	[JsonProperty(PropertyName = "pity_mark_step", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public int PityMarkStep; //Field offset: 0x78
	[JsonProperty(PropertyName = "pity_step_cap", NullValueHandling = NullValueHandling::Ignore (1))]
	public Nullable<Int32> PityStepCap; //Field offset: 0x7C
	[JsonProperty(PropertyName = "pity_pool_id", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public string PityPoolId; //Field offset: 0x88
	[JsonProperty(PropertyName = "pity_super_step", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public int PitySuperStep; //Field offset: 0x90
	[JsonProperty("pity_show_tooltip")]
	public bool PityShowTooltip; //Field offset: 0x94
	[JsonProperty("pity_show_chances_pity")]
	public bool PityShowChancesPity; //Field offset: 0x95
	[JsonProperty("pity_show_chances_super")]
	public bool PityShowChancesSuper; //Field offset: 0x96
	[JsonProperty("pity_show_ec")]
	public bool PityShowEventCenter; //Field offset: 0x97

	[JsonIgnore]
	public GameEventChestData FirstChest
	{
		 get { } //Length: 70
	}

	public GameEventData() { }

	public GameEventChestData get_FirstChest() { }

}
