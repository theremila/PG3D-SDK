namespace Rilisoft;

public class GameEventItemData : ICloneable
{
	[JsonIgnore]
	private Nullable<丁丕三丟业丟七专不> _calculatedCount; //Field offset: 0x10
	[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
	[JsonProperty(PropertyName = "ip", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丂七丙丟丛东丄丑丑 ItemParams; //Field offset: 0x20
	[JsonConverter(typeof(丒丒丙丘七不东丞丏))]
	[JsonProperty(PropertyName = "ar", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal 丂七丙丟丛东丄丑丑 AlternativeReward; //Field offset: 0x60
	[JsonProperty(PropertyName = "sip", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	internal bool ShowInPreview; //Field offset: 0xA0
	[JsonIgnore]
	internal 丂七丙丟丛东丄丑丑 SourceItemParams; //Field offset: 0xA8
	[JsonProperty(PropertyName = "ibc", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	[SerializeField]
	public string BgColor; //Field offset: 0xE8
	[JsonIgnore]
	[SerializeField]
	public int ChestId; //Field offset: 0xF0
	[JsonIgnore]
	internal List<丁丕三丟业丟七专不> CoinsLimits; //Field offset: 0xF8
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
	internal List<丁丕三丟业丟七专不> GemsCoinsLimits; //Field offset: 0x110
	[JsonIgnore]
	internal List<丁丕三丟业丟七专不> GemsLimits; //Field offset: 0x118
	[JsonIgnore]
	[SerializeField]
	public int PresettedCount; //Field offset: 0x120
	[JsonProperty(PropertyName = "ist", DefaultValueHandling = DefaultValueHandling::Ignore (1))]
	[SerializeField]
	public int SubType; //Field offset: 0x124

	[JsonIgnore]
	internal 丁丕三丟业丟七专不 BaseCount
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

	internal 丁丕三丟业丟七专不 get_BaseCount() { }

	public int get_Count() { }

	internal string get_Id() { }

	internal GameEventItemType get_Type() { }

	public virtual string ToString() { }

	public string 丂丞丗不丁三丒丅丑() { }

	private 丁丕三丟业丟七专不 丄万世东丆丐业丄三(bool 丑丛与与丌丏与世东) { }

	public Texture 丄丕丑丏东丞丘东丞() { }

	[CompilerGenerated]
	private bool 且且丟丑丞丑世丐丘(东丏丘世丏三丐三丘 丕丆万业丗丛七专且) { }

	public void 丕丌三世丘世丗丘丁(bool 丑丛与与丌丏与世东) { }

	public string 丘丌三丒丏上专且三() { }

	public string 丘丛不丂丒丘与丌下() { }

	[CompilerGenerated]
	private bool 丟与下下丗东丐丒三(东丏丘世丏三丐三丘 丕丆万业丗丛七专且) { }

}
