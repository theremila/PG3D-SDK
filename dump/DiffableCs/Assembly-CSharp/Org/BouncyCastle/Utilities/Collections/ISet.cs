namespace Org.BouncyCastle.Utilities.Collections;

public interface ISet : ICollection, IEnumerable
{

	public bool IsEmpty
	{
		 get { } //Length: 0
	}

	public bool IsFixedSize
	{
		 get { } //Length: 0
	}

	public bool IsReadOnly
	{
		 get { } //Length: 0
	}

	public void Add(object o) { }

	public void AddAll(IEnumerable e) { }

	public void Clear() { }

	public bool Contains(object o) { }

	public bool get_IsEmpty() { }

	public bool get_IsFixedSize() { }

	public bool get_IsReadOnly() { }

	public void Remove(object o) { }

	public void RemoveAll(IEnumerable e) { }

}
