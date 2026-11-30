namespace PuppeteerSharp.Helpers;

[Extension]
internal static class DictionaryExtensions
{
	[CompilerGenerated]
	private sealed class <>c__0
	{
		public static readonly <>c__0<TKey, TValue> <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<TKey, TValue>, TKey> <>9__0_0; //Field offset: 0x0
		public static Func<KeyValuePair`2<TKey, TValue>, TValue> <>9__0_1; //Field offset: 0x0

		private static <>c__0`2() { }

		public <>c__0`2() { }

		internal TKey <Clone>b__0_0(KeyValuePair<TKey, TValue> entry) { }

		internal TValue <Clone>b__0_1(KeyValuePair<TKey, TValue> entry) { }

	}


	[Extension]
	internal static Dictionary<TKey, TValue> Clone(Dictionary<TKey, TValue> dic) { }

	[Extension]
	internal static TValue GetValueOrDefault(IDictionary<TKey, TValue> dictionary, TKey key) { }

}
