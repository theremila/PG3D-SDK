namespace MoonSharp.Interpreter.REPL;

internal class ReplInterpreter
{
	private Script m_Script; //Field offset: 0x10
	private string m_CurrentCommand; //Field offset: 0x18
	[CompilerGenerated]
	private bool <HandleDynamicExprs>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <HandleClassicExprsSyntax>k__BackingField; //Field offset: 0x21

	public override string ClassicPrompt
	{
		 get { } //Length: 97
	}

	public override string CurrentPendingCommand
	{
		 get { } //Length: 5
	}

	public bool HandleClassicExprsSyntax
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool HandleDynamicExprs
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public override bool HasPendingCommand
	{
		 get { } //Length: 30
	}

	public ReplInterpreter(Script script) { }

	public override DynValue Evaluate(string input) { }

	public override string get_ClassicPrompt() { }

	public override string get_CurrentPendingCommand() { }

	[CompilerGenerated]
	public bool get_HandleClassicExprsSyntax() { }

	[CompilerGenerated]
	public bool get_HandleDynamicExprs() { }

	public override bool get_HasPendingCommand() { }

	[CompilerGenerated]
	public void set_HandleClassicExprsSyntax(bool value) { }

	[CompilerGenerated]
	public void set_HandleDynamicExprs(bool value) { }

}
