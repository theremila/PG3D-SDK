namespace ZeroFormatter.Formatters;

internal class ErrorFormatter : Formatter<TTypeResolver, T>, IErrorFormatter
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TTypeResolver, T> <>9; //Field offset: 0x0
		public static Func<Type, String> <>9__1_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal string <.ctor>b__1_0(Type x) { }

	}

	private readonly InvalidOperationException exception; //Field offset: 0x0

	public ErrorFormatter`2() { }

	public ErrorFormatter`2(Exception ex) { }

	public ErrorFormatter`2(InvalidOperationException exception) { }

	public virtual T Deserialize(ref Byte[] bytes, int offset, DirtyTracker tracker, out int byteSize) { }

	public override InvalidOperationException GetException() { }

	public virtual Nullable<Int32> GetLength() { }

	public virtual int Serialize(ref Byte[] bytes, int offset, T value) { }

}
