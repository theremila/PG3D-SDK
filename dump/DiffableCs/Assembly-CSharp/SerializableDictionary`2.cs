//Type is in global namespace

public abstract class SerializableDictionary : ISerializationCallbackReceiver
{
	[SerializeField]
	private K[] keys; //Field offset: 0x0
	[SerializeField]
	private V[] values; //Field offset: 0x0
	public Dictionary<K, V> dictionary; //Field offset: 0x0

	protected SerializableDictionary`2() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	public static T 东丘丅丂丁丛下丌丗() { }

}
