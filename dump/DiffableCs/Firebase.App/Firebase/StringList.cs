namespace Firebase;

[DefaultMember("Item")]
internal class StringList : IDisposable, IEnumerable, IList<String>, ICollection<String>, IEnumerable<String>
{
	internal sealed class StringListEnumerator : IEnumerator, IEnumerator<String>, IDisposable
	{
		private StringList collectionRef; //Field offset: 0x10
		private int currentIndex; //Field offset: 0x18
		private object currentObject; //Field offset: 0x20
		private int currentSize; //Field offset: 0x28

		public override string Current
		{
			 get { } //Length: 288
		}

		private override object global::System.Collections.IEnumerator.Current
		{
			private get { } //Length: 288
		}

		public StringListEnumerator(StringList collection) { }

		public override void Dispose() { }

		public override string get_Current() { }

		private override object global::System.Collections.IEnumerator.get_Current() { }

		public override bool MoveNext() { }

		public override void Reset() { }

	}

	private HandleRef swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x20

	public override int Count
	{
		 get { } //Length: 291
	}

	public override bool IsReadOnly
	{
		 get { } //Length: 5
	}

	public override string Item
	{
		 get { } //Length: 325
		 set { } //Length: 337
	}

	internal StringList(IntPtr cPtr, bool cMemoryOwn) { }

	public StringList() { }

	public override void Add(string x) { }

	public override void Clear() { }

	public override bool Contains(string value) { }

	public void CopyTo(int index, String[] array, int arrayIndex, int count) { }

	public override void CopyTo(String[] array, int arrayIndex) { }

	public override void Dispose() { }

	public override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public override int get_Count() { }

	public override bool get_IsReadOnly() { }

	public override string get_Item(int index) { }

	internal static HandleRef getCPtr(StringList obj) { }

	private string getitem(int index) { }

	private string getitemcopy(int index) { }

	private override IEnumerator<String> global::System.Collections.Generic.IEnumerable<System.String>.GetEnumerator() { }

	private override IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { }

	public override int IndexOf(string value) { }

	public override void Insert(int index, string x) { }

	public override bool Remove(string value) { }

	public override void RemoveAt(int index) { }

	public override void set_Item(int index, string value) { }

	private void setitem(int index, string val) { }

	private uint size() { }

}
