namespace ZeroFormatter.Comparers;

internal static class ZeroFormatterEqualityComparer
{
	private static IEqualityComparer<T> defaultComparer; //Field offset: 0x0

	public private static IEqualityComparer<T> Default
	{
		 get { } //Length: 153
		private set { } //Length: 215
	}

	public static IEqualityComparer<T> NondeterministicSafeFallbacked
	{
		 get { } //Length: 453
	}

	private static ZeroFormatterEqualityComparer`1() { }

	public static IEqualityComparer<T> get_Default() { }

	public static IEqualityComparer<T> get_NondeterministicSafeFallbacked() { }

	public static void Register(IEqualityComparer<T> comparer) { }

	private static void set_Default(IEqualityComparer<T> value) { }

}
