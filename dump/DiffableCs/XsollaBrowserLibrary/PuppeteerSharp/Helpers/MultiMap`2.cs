namespace PuppeteerSharp.Helpers;

internal class MultiMap
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TKey, TValue> <>9; //Field offset: 0x0
		public static Func<TKey, ICollection`1<TValue>> <>9__1_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal ICollection<TValue> <Add>b__1_0(TKey _) { }

	}

	private readonly ConcurrentDictionary<TKey, ICollection`1<TValue>> _map; //Field offset: 0x0

	public MultiMap`2() { }

	internal void Add(TKey key, TValue value) { }

	internal bool Delete(TKey key, TValue value) { }

	internal ICollection<TValue> Get(TKey key) { }

}
