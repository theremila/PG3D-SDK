namespace MoonSharp.Interpreter.Debugging;

internal sealed class DebugService : IScriptPrivateResource
{
	private Processor m_Processor; //Field offset: 0x10
	[CompilerGenerated]
	private Script <OwnerScript>k__BackingField; //Field offset: 0x18

	public private override Script OwnerScript
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	internal DebugService(Script script, Processor processor) { }

	[CompilerGenerated]
	public override Script get_OwnerScript() { }

	public HashSet<Int32> ResetBreakPoints(SourceCode src, HashSet<Int32> lines) { }

	[CompilerGenerated]
	private void set_OwnerScript(Script value) { }

}
