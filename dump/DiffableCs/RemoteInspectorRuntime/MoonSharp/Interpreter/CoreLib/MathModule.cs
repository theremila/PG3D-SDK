namespace MoonSharp.Interpreter.CoreLib;

[MoonSharpModule(Namespace = "math")]
internal class MathModule
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Double, Double> <>9__9_0; //Field offset: 0x8
		public static Func<Double, Double> <>9__10_0; //Field offset: 0x10
		public static Func<Double, Double> <>9__11_0; //Field offset: 0x18
		public static Func<Double, Double> <>9__12_0; //Field offset: 0x20
		public static Func<Double, Double, Double> <>9__13_0; //Field offset: 0x28
		public static Func<Double, Double> <>9__14_0; //Field offset: 0x30
		public static Func<Double, Double> <>9__15_0; //Field offset: 0x38
		public static Func<Double, Double> <>9__16_0; //Field offset: 0x40
		public static Func<Double, Double> <>9__17_0; //Field offset: 0x48
		public static Func<Double, Double> <>9__18_0; //Field offset: 0x50
		public static Func<Double, Double> <>9__19_0; //Field offset: 0x58
		public static Func<Double, Double, Double> <>9__20_0; //Field offset: 0x60
		public static Func<Double, Double, Double> <>9__22_0; //Field offset: 0x68
		public static Func<Double, Double, Double> <>9__23_0; //Field offset: 0x70
		public static Func<Double, Double, Double> <>9__24_0; //Field offset: 0x78
		public static Func<Double, Double, Double> <>9__25_0; //Field offset: 0x80
		public static Func<Double, Double, Double> <>9__27_0; //Field offset: 0x88
		public static Func<Double, Double> <>9__28_0; //Field offset: 0x90
		public static Func<Double, Double> <>9__31_0; //Field offset: 0x98
		public static Func<Double, Double> <>9__32_0; //Field offset: 0xA0
		public static Func<Double, Double> <>9__33_0; //Field offset: 0xA8
		public static Func<Double, Double> <>9__34_0; //Field offset: 0xB0
		public static Func<Double, Double> <>9__35_0; //Field offset: 0xB8

		private static <>c() { }

		public <>c() { }

		internal double <abs>b__9_0(double d) { }

		internal double <acos>b__10_0(double d) { }

		internal double <asin>b__11_0(double d) { }

		internal double <atan>b__12_0(double d) { }

		internal double <atan2>b__13_0(double d1, double d2) { }

		internal double <ceil>b__14_0(double d) { }

		internal double <cos>b__15_0(double d) { }

		internal double <cosh>b__16_0(double d) { }

		internal double <deg>b__17_0(double d) { }

		internal double <exp>b__18_0(double d) { }

		internal double <floor>b__19_0(double d) { }

		internal double <fmod>b__20_0(double d1, double d2) { }

		internal double <ldexp>b__22_0(double d1, double d2) { }

		internal double <log>b__23_0(double d1, double d2) { }

		internal double <max>b__24_0(double d1, double d2) { }

		internal double <min>b__25_0(double d1, double d2) { }

		internal double <pow>b__27_0(double d1, double d2) { }

		internal double <rad>b__28_0(double d) { }

		internal double <sin>b__31_0(double d) { }

		internal double <sinh>b__32_0(double d) { }

		internal double <sqrt>b__33_0(double d) { }

		internal double <tan>b__34_0(double d) { }

		internal double <tanh>b__35_0(double d) { }

	}

	[MoonSharpModuleConstant]
	public const double pi; //Field offset: 0x0
	[MoonSharpModuleConstant]
	public const double huge; //Field offset: 0x0

	public MathModule() { }

	[MoonSharpModuleMethod]
	public static DynValue abs(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue acos(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue asin(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue atan(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue atan2(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue ceil(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue cos(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue cosh(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue deg(ScriptExecutionContext executionContext, CallbackArguments args) { }

	private static DynValue exec1(CallbackArguments args, string funcName, Func<Double, Double> func) { }

	private static DynValue exec2(CallbackArguments args, string funcName, Func<Double, Double, Double> func) { }

	private static DynValue exec2n(CallbackArguments args, string funcName, double defVal, Func<Double, Double, Double> func) { }

	private static DynValue execaccum(CallbackArguments args, string funcName, Func<Double, Double, Double> func) { }

	[MoonSharpModuleMethod]
	public static DynValue exp(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue floor(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue fmod(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue frexp(ScriptExecutionContext executionContext, CallbackArguments args) { }

	private static Random GetRandom(Script s) { }

	[MoonSharpModuleMethod]
	public static DynValue ldexp(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue log(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue max(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue min(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue modf(ScriptExecutionContext executionContext, CallbackArguments args) { }

	public static void MoonSharpInit(Table globalTable, Table ioTable) { }

	[MoonSharpModuleMethod]
	public static DynValue pow(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue rad(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue random(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue randomseed(ScriptExecutionContext executionContext, CallbackArguments args) { }

	private static void SetRandom(Script s, Random random) { }

	[MoonSharpModuleMethod]
	public static DynValue sin(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue sinh(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue sqrt(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue tan(ScriptExecutionContext executionContext, CallbackArguments args) { }

	[MoonSharpModuleMethod]
	public static DynValue tanh(ScriptExecutionContext executionContext, CallbackArguments args) { }

}
