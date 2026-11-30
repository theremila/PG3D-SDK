namespace MoonSharp.Interpreter;

[Extension]
internal static class Extension_Methods
{

	[Extension]
	public static TValue GetOrCreate(Dictionary<TKey, TValue> dictionary, TKey key, Func<TValue> creator) { }

	[Extension]
	public static TValue GetOrDefault(Dictionary<TKey, TValue> dictionary, TKey key) { }

}
