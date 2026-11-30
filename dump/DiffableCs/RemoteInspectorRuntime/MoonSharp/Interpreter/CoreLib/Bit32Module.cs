namespace MoonSharp.Interpreter.CoreLib;

[MoonSharpModule(Namespace = "bit32")]
internal class Bit32Module
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UInt32, UInt32, UInt32> <>9__11_0; //Field offset: 0x8
		public static Func<UInt32, UInt32, UInt32> <>9__12_0; //Field offset: 0x10
		public static Func<UInt32, UInt32, UInt32> <>9__13_0; //Field offset: 0x18
		public static Func<UInt32, UInt32, UInt32> <>9__15_0; //Field offset: 0x20

		private static <>c() { }

		public <>c() { }

		internal uint <band>b__11_0(uint x, uint y) { }

		internal uint <bor>b__13_0(uint x, uint y) { }

		internal uint <btest>b__12_0(uint x, uint y) { }

		internal uint <bxor>b__15_0(uint x, uint y) { }

	}

	private static readonly UInt32[] MASKS; //Field offset: 0x0

	private static Bit32Module() { }

	public Bit32Module() { }

	[MoonSharpModuleMethod]
	public static DynValue arshift(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue band(ScriptExecutionContext executionContext, CallbackArguments args) { }

	public static uint Bitwise(string funcName, CallbackArguments args, Func<UInt32, UInt32, UInt32> accumFunc) { }

	[MoonSharpModuleMethod]
	public static DynValue bnot(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue bor(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue btest(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue bxor(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue extract(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue lrotate(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue lshift(ScriptExecutionContext executionContext, CallbackArguments args) { }

	private static uint NBitMask(int bits) { }

	[MoonSharpModuleMethod]
	public static DynValue replace(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue rrotate(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue rshift(ScriptExecutionContext executionContext, CallbackArguments args) { }

	private static int ToInt32(DynValue v) { }

	private static uint ToUInt32(DynValue v) { }

	private static void ValidatePosWidth(string func, int argPos, int pos, int width) { }

}
