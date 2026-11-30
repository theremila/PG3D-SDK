namespace HuaweiMobileServices.Utils;

internal class MapListener : AndroidJavaProxy
{
	private readonly IMap<K, V> iMapListener; //Field offset: 0x0

	public MapListener`2(IMap<K, V> iMap) { }

	public bool ContainsKey(K key) { }

	public bool ContainsValue(V value) { }

	public V Get(K key) { }

	public bool IsEmpty() { }

	public V Put(K key, V value) { }

	public int Size() { }

}
