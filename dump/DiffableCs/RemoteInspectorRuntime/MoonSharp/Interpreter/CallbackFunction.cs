namespace MoonSharp.Interpreter;

internal sealed class CallbackFunction : RefIdObject
{
	private static InteropAccessMode m_DefaultAccessMode; //Field offset: 0x0
	[CompilerGenerated]
	private string <Name>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private Func<ScriptExecutionContext, CallbackArguments, DynValue> <ClrCallback>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private object <AdditionalData>k__BackingField; //Field offset: 0x28

	public object AdditionalData
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public private Func<ScriptExecutionContext, CallbackArguments, DynValue> ClrCallback
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public static InteropAccessMode DefaultAccessMode
	{
		 get { } //Length: 77
		 set { } //Length: 169
	}

	public private string Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private static CallbackFunction() { }

	public CallbackFunction(Func<ScriptExecutionContext, CallbackArguments, DynValue> callBack, string name = null) { }

	public static bool CheckCallbackSignature(MethodInfo mi, bool requirePublicVisibility) { }

	public static CallbackFunction FromDelegate(Script script, Delegate del, InteropAccessMode accessMode = 7) { }

	public static CallbackFunction FromMethodInfo(Script script, MethodInfo mi, object obj = null, InteropAccessMode accessMode = 7) { }

	[CompilerGenerated]
	public object get_AdditionalData() { }

	[CompilerGenerated]
	public Func<ScriptExecutionContext, CallbackArguments, DynValue> get_ClrCallback() { }

	public static InteropAccessMode get_DefaultAccessMode() { }

	[CompilerGenerated]
	public string get_Name() { }

	public DynValue Invoke(ScriptExecutionContext executionContext, IList<DynValue> args, bool isMethodCall = false) { }

	[CompilerGenerated]
	public void set_AdditionalData(object value) { }

	[CompilerGenerated]
	private void set_ClrCallback(Func<ScriptExecutionContext, CallbackArguments, DynValue> value) { }

	public static void set_DefaultAccessMode(InteropAccessMode value) { }

	[CompilerGenerated]
	private void set_Name(string value) { }

}
