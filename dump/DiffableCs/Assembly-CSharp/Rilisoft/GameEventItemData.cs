namespace Rilisoft;

public class GameEventItemData : ICloneable
{
	[JsonIgnore]
	private Nullable<丑丑丗丂丝丗丕三专> _calculatedCount; //Field offset: 0x10
	[JsonConverter(typeof(丏丝且三与东丆丏万))]
	[JsonProperty(PropertyName = "ip", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 上丕丂业丈丐七丆上 ItemParams; //Field offset: 0x20
	[JsonConverter(typeof(丏丝且三与东丆丏万))]
	[JsonProperty(PropertyName = "ar", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 上丕丂业丈丐七丆上 AlternativeReward; //Field offset: 0x60
	[JsonProperty(PropertyName = "sip", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool ShowInPreview; //Field offset: 0xA0
	[JsonIgnore]
	internal 上丕丂业丈丐七丆上 SourceItemParams; //Field offset: 0xA8
	[JsonProperty(PropertyName = "ibc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	[SerializeField]
	public string BgColor; //Field offset: 0xE8
	[JsonIgnore]
	[SerializeField]
	public int ChestId; //Field offset: 0xF0
	[JsonIgnore]
	internal List<丑丑丗丂丝丗丕三专> CoinsLimits; //Field offset: 0xF8
	[JsonIgnore]
	[SerializeField]
	public int ContainerId; //Field offset: 0x100
	[JsonProperty(PropertyName = "idc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	[SerializeField]
	public float DropChance; //Field offset: 0x104
	[JsonIgnore]
	[SerializeField]
	public int EventId; //Field offset: 0x108
	[JsonProperty(PropertyName = "es", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	[SerializeField]
	public int ExtSort; //Field offset: 0x10C
	[JsonIgnore]
	internal List<丑丑丗丂丝丗丕三专> GemsCoinsLimits; //Field offset: 0x110
	[JsonIgnore]
	internal List<丑丑丗丂丝丗丕三专> GemsLimits; //Field offset: 0x118
	[JsonIgnore]
	[SerializeField]
	public int PresettedCount; //Field offset: 0x120
	[JsonProperty(PropertyName = "ist", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	[SerializeField]
	public int SubType; //Field offset: 0x124

	[JsonIgnore]
	internal 丑丑丗丂丝丗丕三专 BaseCount
	{
		internal get { } //Length: 28
	}

	[JsonIgnore]
	public int Count
	{
		 get { } //Length: 264
	}

	[JsonIgnore]
	internal string Id
	{
		internal get { } //Length: 42
	}

	[JsonIgnore]
	internal GameEventItemType Type
	{
		internal get { } //Length: 28
	}

	public GameEventItemData() { }

	public override object Clone() { }

	internal 丑丑丗丂丝丗丕三专 get_BaseCount() { }

	public int get_Count() { }

	internal string get_Id() { }

	internal GameEventItemType get_Type() { }

	public virtual string ToString() { }

	public string 丁万下专丆丄下丘一() { }

	public string 三三丕下丁三丗丄下() { }

	public Texture 丌丆丐丟丐世专专丅() { }

	[CompilerGenerated]
	private bool 丌上丟丌与丕丐丂世(下七丈丑业万一丛丟 丏丘东丗万东丕丗丑) { }

	private 丑丑丗丂丝丗丕三专 不丛上一丁七万丒七(bool 丙丝丈业不丆丝万世) { }

	[CompilerGenerated]
	private bool 与世丐丄丟丞丑东丆(下七丈丑业万一丛丟 丏丘东丗万东丕丗丑) { }

	public string 丑丒不万丞丛丅专丒() { }

	public void 丗丌丗上丕丐丄丏三(bool 丙丝丈业不丆丝万世) { }

}
