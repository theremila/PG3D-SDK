namespace MoonSharp.Interpreter;

internal class ScriptOptions
{
	[CompilerGenerated]
	private IScriptLoader <ScriptLoader>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Action<String> <DebugPrint>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Func<String, String> <DebugInput>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private bool <UseLuaErrorLocations>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private ColonOperatorBehaviour <ColonOperatorClrCallbackBehaviour>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private Stream <Stdin>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private Stream <Stdout>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private Stream <Stderr>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private int <TailCallOptimizationThreshold>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private bool <CheckThreadAccess>k__BackingField; //Field offset: 0x4C

	public bool CheckThreadAccess
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ColonOperatorBehaviour ColonOperatorClrCallbackBehaviour
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Func<String, String> DebugInput
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Action<String> DebugPrint
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public IScriptLoader ScriptLoader
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Stream Stderr
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Stream Stdin
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Stream Stdout
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public int TailCallOptimizationThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool UseLuaErrorLocations
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	internal ScriptOptions() { }

	internal ScriptOptions(ScriptOptions defaults) { }

	[CompilerGenerated]
	public bool get_CheckThreadAccess() { }

	[CompilerGenerated]
	public ColonOperatorBehaviour get_ColonOperatorClrCallbackBehaviour() { }

	[CompilerGenerated]
	public Func<String, String> get_DebugInput() { }

	[CompilerGenerated]
	public Action<String> get_DebugPrint() { }

	[CompilerGenerated]
	public IScriptLoader get_ScriptLoader() { }

	[CompilerGenerated]
	public Stream get_Stderr() { }

	[CompilerGenerated]
	public Stream get_Stdin() { }

	[CompilerGenerated]
	public Stream get_Stdout() { }

	[CompilerGenerated]
	public int get_TailCallOptimizationThreshold() { }

	[CompilerGenerated]
	public bool get_UseLuaErrorLocations() { }

	[CompilerGenerated]
	public void set_CheckThreadAccess(bool value) { }

	[CompilerGenerated]
	public void set_ColonOperatorClrCallbackBehaviour(ColonOperatorBehaviour value) { }

	[CompilerGenerated]
	public void set_DebugInput(Func<String, String> value) { }

	[CompilerGenerated]
	public void set_DebugPrint(Action<String> value) { }

	[CompilerGenerated]
	public void set_ScriptLoader(IScriptLoader value) { }

	[CompilerGenerated]
	public void set_Stderr(Stream value) { }

	[CompilerGenerated]
	public void set_Stdin(Stream value) { }

	[CompilerGenerated]
	public void set_Stdout(Stream value) { }

	[CompilerGenerated]
	public void set_TailCallOptimizationThreshold(int value) { }

	[CompilerGenerated]
	public void set_UseLuaErrorLocations(bool value) { }

}
