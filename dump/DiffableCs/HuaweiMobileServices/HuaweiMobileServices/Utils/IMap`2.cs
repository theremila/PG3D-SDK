namespace HuaweiMobileServices.Utils;

public interface IMap
{

	public bool ContainsKey(K key) { }

	public bool ContainsValue(V value) { }

	public V Get(K key) { }

	public bool IsEmpty() { }

	public V Put(K key, V value) { }

	public int Size() { }

}
