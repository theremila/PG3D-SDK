namespace MoonSharp.Interpreter.DataStructs;

internal class LinkedListIndex
{
	private LinkedList<TValue> m_LinkedList; //Field offset: 0x0
	private Dictionary<TKey, LinkedListNode`1<TValue>> m_Map; //Field offset: 0x0

	public LinkedListIndex`2(LinkedList<TValue> linkedList) { }

	public void Add(TKey key, TValue value) { }

	public void Clear() { }

	public bool ContainsKey(TKey key) { }

	public LinkedListNode<TValue> Find(TKey key) { }

	public bool Remove(TKey key) { }

	public TValue Set(TKey key, TValue value) { }

}
