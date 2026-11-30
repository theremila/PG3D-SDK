namespace ZeroFormatter.Formatters;

internal abstract class Formatter : IFormatter
{
	private static Formatter<TTypeResolver, T> defaultFormatter; //Field offset: 0x0

	public private static Formatter<TTypeResolver, T> Default
	{
		 get { } //Length: 153
		private set { } //Length: 336
	}

	public override bool NoUseDirtyTracker
	{
		 get { } //Length: 3
	}

	private static Formatter`2() { }

	[Preserve]
	public Formatter`2() { }

	public abstract T Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public static Formatter<TTypeResolver, T> get_Default() { }

	public override bool get_NoUseDirtyTracker() { }

	public abstract Nullable<Int32> GetLength() { }

	public static void Register(Formatter<TTypeResolver, T> formatter) { }

	public abstract int Serialize(ref Byte[] bytes, int offset, T value) { }

	private static void set_Default(Formatter<TTypeResolver, T> value) { }

}
