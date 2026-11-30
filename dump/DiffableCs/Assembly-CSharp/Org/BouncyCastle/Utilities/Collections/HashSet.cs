namespace Org.BouncyCastle.Utilities.Collections;

public class HashSet : ISet, ICollection, IEnumerable
{
	private readonly IDictionary impl; //Field offset: 0x10

	public override int Count
	{
		 get { } //Length: 73
	}

	public override bool IsEmpty
	{
		 get { } //Length: 79
	}

	public override bool IsFixedSize
	{
		 get { } //Length: 73
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 73
	}

	public override bool IsSynchronized
	{
		 get { } //Length: 73
	}

	public override object SyncRoot
	{
		 get { } //Length: 73
	}

	public HashSet() { }

	public HashSet(IEnumerable s) { }

	public override void Add(object o) { }

	public override void AddAll(IEnumerable e) { }

	public override void Clear() { }

	public override bool Contains(object o) { }

	public override void CopyTo(Array array, int index) { }

	public override int get_Count() { }

	public override bool get_IsEmpty() { }

	public override bool get_IsFixedSize() { }

	public override bool get_IsReadOnly() { }

	public override bool get_IsSynchronized() { }

	public override object get_SyncRoot() { }

	public override IEnumerator GetEnumerator() { }

	public override void Remove(object o) { }

	public override void RemoveAll(IEnumerable e) { }

}
