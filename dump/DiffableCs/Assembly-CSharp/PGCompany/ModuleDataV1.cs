namespace PGCompany;

public class ModuleDataV1 : IEquatable<ModuleDataV1>
{
	[JsonProperty("id")]
	internal string Id; //Field offset: 0x10
	[JsonProperty("s")]
	private 丑丑丗丂丝丗丕三专 _indexContainer; //Field offset: 0x18
	[JsonProperty("t")]
	internal ModuleType Type; //Field offset: 0x20
	[JsonProperty("c")]
	internal ModuleCategory Category; //Field offset: 0x24
	[JsonProperty("up")]
	internal 丑丑丗丂丝丗丕三专 Up; //Field offset: 0x28
	[JsonProperty("m")]
	private 业七世丏世丕丗丏丑 _modificatorContainer; //Field offset: 0x30
	[JsonConverter(typeof(丏且丝丛下丒下丏万))]
	[JsonProperty("dp")]
	internal 丘丒七万丁丅下且丆 DetachPrice; //Field offset: 0x40
	[JsonConverter(typeof(丏且丝丛下丒下丏万))]
	[JsonProperty("dsp")]
	internal 丘丒七万丁丅下且丆 DestroyPrice; //Field offset: 0x48
	[JsonConverter(typeof(丏且丝丛下丒下丏万))]
	[JsonProperty("upp")]
	internal 丘丒七万丁丅下且丆 UpgradePrice; //Field offset: 0x50
	[JsonProperty("e")]
	internal 丑丑丗丂丝丗丕三专 Weight; //Field offset: 0x58
	[JsonProperty("u")]
	internal 丑丑丗丂丝丗丕三专 CountForUp; //Field offset: 0x60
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

	public override bool Equals(ModuleDataV1 丙丁不下下丅东丄三) { }

	public virtual bool Equals(object 丕世上丌丆丌丑丆且) { }

	internal int get_Index() { }

	internal float get_Modificator() { }

	internal void set_Index(int 丞丟丙丅下万丒丙七) { }

	internal void set_Modificator(float 丞丟丙丅下万丒丙七) { }

}
