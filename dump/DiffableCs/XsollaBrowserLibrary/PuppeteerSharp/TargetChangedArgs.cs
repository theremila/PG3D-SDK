namespace PuppeteerSharp;

internal class TargetChangedArgs
{
	private TargetInfo _targetInfo; //Field offset: 0x10
	[CompilerGenerated]
	private Target <Target>k__BackingField; //Field offset: 0x18

	public internal Target Target
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 13
	}

	public internal TargetInfo TargetInfo
	{
		 get { } //Length: 36
		internal set { } //Length: 13
	}

	public TargetChangedArgs() { }

	[CompilerGenerated]
	public Target get_Target() { }

	public TargetInfo get_TargetInfo() { }

	[CompilerGenerated]
	internal void set_Target(Target value) { }

	internal void set_TargetInfo(TargetInfo value) { }

}
