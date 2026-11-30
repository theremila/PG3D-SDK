namespace MoonSharp.Interpreter.Platforms;

internal static class PlatformAutoDetector
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Assembly, IEnumerable`1<Type>> <>9__28_0; //Field offset: 0x8
		public static Func<Type, Boolean> <>9__28_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal IEnumerable<Type> <AutoDetectPlatformFlags>b__28_0(Assembly a) { }

		internal bool <AutoDetectPlatformFlags>b__28_1(Type t) { }

	}

	private static Nullable<Boolean> m_IsRunningOnAOT; //Field offset: 0x0
	private static bool m_AutoDetectionsDone; //Field offset: 0x2
	[CompilerGenerated]
	private static bool <IsRunningOnMono>k__BackingField; //Field offset: 0x3
	[CompilerGenerated]
	private static bool <IsRunningOnClr4>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	private static bool <IsRunningOnUnity>k__BackingField; //Field offset: 0x5
	[CompilerGenerated]
	private static bool <IsPortableFramework>k__BackingField; //Field offset: 0x6
	[CompilerGenerated]
	private static bool <IsUnityNative>k__BackingField; //Field offset: 0x7
	[CompilerGenerated]
	private static bool <IsUnityIL2CPP>k__BackingField; //Field offset: 0x8

	public private static bool IsPortableFramework
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 84
	}

	public static bool IsRunningOnAOT
	{
		 get { } //Length: 554
	}

	public private static bool IsRunningOnClr4
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 84
	}

	public private static bool IsRunningOnMono
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 84
	}

	public private static bool IsRunningOnUnity
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 84
	}

	public private static bool IsUnityIL2CPP
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 84
	}

	public private static bool IsUnityNative
	{
		[CompilerGenerated]
		 get { } //Length: 79
		[CompilerGenerated]
		private set { } //Length: 84
	}

	private static PlatformAutoDetector() { }

	private static void AutoDetectPlatformFlags() { }

	[CompilerGenerated]
	public static bool get_IsPortableFramework() { }

	public static bool get_IsRunningOnAOT() { }

	[CompilerGenerated]
	public static bool get_IsRunningOnClr4() { }

	[CompilerGenerated]
	public static bool get_IsRunningOnMono() { }

	[CompilerGenerated]
	public static bool get_IsRunningOnUnity() { }

	[CompilerGenerated]
	public static bool get_IsUnityIL2CPP() { }

	[CompilerGenerated]
	public static bool get_IsUnityNative() { }

	internal static IPlatformAccessor GetDefaultPlatform() { }

	internal static IScriptLoader GetDefaultScriptLoader() { }

	[CompilerGenerated]
	private static void set_IsPortableFramework(bool value) { }

	[CompilerGenerated]
	private static void set_IsRunningOnClr4(bool value) { }

	[CompilerGenerated]
	private static void set_IsRunningOnMono(bool value) { }

	[CompilerGenerated]
	private static void set_IsRunningOnUnity(bool value) { }

	[CompilerGenerated]
	private static void set_IsUnityIL2CPP(bool value) { }

	[CompilerGenerated]
	private static void set_IsUnityNative(bool value) { }

}
