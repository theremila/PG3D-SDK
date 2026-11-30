namespace MoonSharp.Interpreter;

[Extension]
internal static class LinqHelpers
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<DynValue, Object> <>9__2_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal object <AsObjects>b__2_0(DynValue v) { }

	}

	[CompilerGenerated]
	private sealed class <>c__0
	{
		public static readonly <>c__0<T> <>9; //Field offset: 0x0
		public static Func<DynValue, T> <>9__0_1; //Field offset: 0x0

		private static <>c__0`1() { }

		public <>c__0`1() { }

		internal T <Convert>b__0_1(DynValue v) { }

	}

	[CompilerGenerated]
	private sealed class <>c__3
	{
		public static readonly <>c__3<T> <>9; //Field offset: 0x0
		public static Func<DynValue, T> <>9__3_0; //Field offset: 0x0

		private static <>c__3`1() { }

		public <>c__3`1() { }

		internal T <AsObjects>b__3_0(DynValue v) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public DataType type; //Field offset: 0x0

		public <>c__DisplayClass0_0`1() { }

		internal bool <Convert>b__0(DynValue v) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass1_0
	{
		public DataType type; //Field offset: 0x10

		public <>c__DisplayClass1_0() { }

		internal bool <OfDataType>b__0(DynValue v) { }

	}


	[Extension]
	public static IEnumerable<Object> AsObjects(IEnumerable<DynValue> enumerable) { }

	[Extension]
	public static IEnumerable<T> AsObjects(IEnumerable<DynValue> enumerable) { }

	[Extension]
	public static IEnumerable<T> Convert(IEnumerable<DynValue> enumerable, DataType type) { }

	[Extension]
	public static IEnumerable<DynValue> OfDataType(IEnumerable<DynValue> enumerable, DataType type) { }

}
