namespace PGCompany;

public class ModuleDataV1 : IEquatable<ModuleDataV1>
{
	[JsonProperty("id")]
	internal string Id; //Field offset: 0x10
	[JsonProperty("s")]
	private 丁丕三丟业丟七专不 _indexContainer; //Field offset: 0x18
	[JsonProperty("t")]
	internal ModuleType Type; //Field offset: 0x20
	[JsonProperty("c")]
	internal ModuleCategory Category; //Field offset: 0x24
	[JsonProperty("up")]
	internal 丁丕三丟业丟七专不 Up; //Field offset: 0x28
	[JsonProperty("m")]
	private 丝丙世丈丟丒专丌丌 _modificatorContainer; //Field offset: 0x30
	[JsonConverter(typeof(下丑丕丈丘丁丕一三))]
	[JsonProperty("dp")]
	internal 七丈丂专丐丒丄专东 DetachPrice; //Field offset: 0x40
	[JsonConverter(typeof(下丑丕丈丘丁丕一三))]
	[JsonProperty("dsp")]
	internal 七丈丂专丐丒丄专东 DestroyPrice; //Field offset: 0x48
	[JsonConverter(typeof(下丑丕丈丘丁丕一三))]
	[JsonProperty("upp")]
	internal 七丈丂专丐丒丄专东 UpgradePrice; //Field offset: 0x50
	[JsonProperty("e")]
	internal 丁丕三丟业丟七专不 Weight; //Field offset: 0x58
	[JsonProperty("u")]
	internal 丁丕三丟业丟七专不 CountForUp; //Field offset: 0x60
	internal string modulIdNextUp; //Field offset: 0x68
	internal string modulIdLastUp; //Field offset: 0x70

	internal int Index
	{
		internal get { } //Length: 11
		internal set { } //Length: 30
	}

	internal float Modificator
	{
		internal get { } //Length: 74
		internal set { } //Length: 108
	}

	public ModuleDataV1() { }

	public override bool Equals(ModuleDataV1 东丙丘丘万七且专丗) { }

	public virtual bool Equals(object 且丄丐丄丒丌东丙万) { }

	internal int get_Index() { }

	internal float get_Modificator() { }

	internal void set_Index(int 丞丟丟上七丗不下丐) { }

	internal void set_Modificator(float 丞丟丟上七丗不下丐) { }

}
