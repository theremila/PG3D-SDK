namespace UnityEngine.ProBuilder;

[Extension]
internal static class ArrayUtility
{
	[CompilerGenerated]
	private sealed class <>c__23
	{
		public static readonly <>c__23<T> <>9; //Field offset: 0x0
		public static Func<T, String> <>9__23_0; //Field offset: 0x0

		private static <>c__23`1() { }

		public <>c__23`1() { }

		internal string <ToString>b__23_0(T x) { }

	}


	[Extension]
	public static T[] Add(T[] arr, T val) { }

	public static T[] Fill(T val, int length) { }

	[Extension]
	public static T[] RemoveAt(T[] arr, int index) { }

	[Extension]
	public static string ToString(IEnumerable<T> arr, string separator = ", ") { }

}
