namespace Prime31.Reflection;

[DefaultMember("Item")]
public class SafeDictionary
{
	private readonly object _padlock; //Field offset: 0x0
	private readonly Dictionary<TKey, TValue> _dictionary; //Field offset: 0x0

	public SafeDictionary`2() { }

	public void add(TKey key, TValue value) { }

	public IEnumerator<KeyValuePair`2<TKey, TValue>> GetEnumerator() { }

	public bool tryGetValue(TKey key, out TValue value) { }

}
