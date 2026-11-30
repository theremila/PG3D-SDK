namespace MoonSharp.Interpreter.DataStructs;

internal class MultiDictionary
{
	private Dictionary<K, List`1<V>> m_Map; //Field offset: 0x0
	private V[] m_DefaultRet; //Field offset: 0x0

	public IEnumerable<K> Keys
	{
		 get { } //Length: 45
	}

	public MultiDictionary`2() { }

	public MultiDictionary`2(IEqualityComparer<K> eqComparer) { }

	public bool Add(K key, V value) { }

	public void Clear() { }

	public bool ContainsKey(K key) { }

	public IEnumerable<V> Find(K key) { }

	public IEnumerable<K> get_Keys() { }

	public void Remove(K key) { }

	public bool RemoveValue(K key, V value) { }

}
