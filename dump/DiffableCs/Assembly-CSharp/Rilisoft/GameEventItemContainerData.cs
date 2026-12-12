namespace Rilisoft;

public class GameEventItemContainerData
{
	[JsonProperty(PropertyName = "cid", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public int ContainerId; //Field offset: 0x10
	[JsonConverter(typeof(专丙丄丕丆万丕专丟))]
	[JsonProperty(PropertyName = "ct", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public GameEventItemContainerContentType ContentType; //Field offset: 0x14
	[JsonConverter(typeof(专丙丄丕丆万丕专丟))]
	[JsonProperty(PropertyName = "dct", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public 丙七丞七丈上丗世专 DropCategory; //Field offset: 0x18
	[JsonProperty(PropertyName = "dch", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public float DropChance; //Field offset: 0x1C
	[JsonConverter(typeof(专丙丄丕丆万丕专丟))]
	[JsonProperty(PropertyName = "idt", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	public GameEventContainerDropType DropType; //Field offset: 0x20
	[JsonProperty(PropertyName = "pity_weight", NullValueHandling = NullValueHandling::Ignore (1))]
	public Nullable<Single> PityWeight; //Field offset: 0x24
	[JsonProperty("it")]
	public List<GameEventItemData> Items; //Field offset: 0x30

	public GameEventItemContainerData() { }

}
