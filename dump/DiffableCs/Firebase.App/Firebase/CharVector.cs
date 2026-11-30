namespace Firebase;

[DefaultMember("Item")]
internal class CharVector : IDisposable, IEnumerable, IList<Byte>, ICollection<Byte>, IEnumerable<Byte>
{
	internal sealed class CharVectorEnumerator : IEnumerator, IEnumerator<Byte>, IDisposable
	{
		private CharVector collectionRef; //Field offset: 0x10
		private int currentIndex; //Field offset: 0x18
		private object currentObject; //Field offset: 0x20
		private int currentSize; //Field offset: 0x28

		public override byte Current
		{
			 get { } //Length: 298
		}

		private override object global::System.Collections.IEnumerator.Current
		{
			private get { } //Length: 323
		}

		public CharVectorEnumerator(CharVector collection) { }

		public override void Dispose() { }

		public override byte get_Current() { }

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

	public override byte Item
	{
		 get { } //Length: 306
		 set { } //Length: 318
	}

	internal CharVector(IntPtr cPtr, bool cMemoryOwn) { }

	public override void Add(byte x) { }

	public override void Clear() { }

	public override bool Contains(byte value) { }

	public void CopyTo(Byte[] array) { }

	public override void CopyTo(Byte[] array, int arrayIndex) { }

	public void CopyTo(int index, Byte[] array, int arrayIndex, int count) { }

	public override void Dispose() { }

	public override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public override int get_Count() { }

	public override bool get_IsReadOnly() { }

	public override byte get_Item(int index) { }

	private byte getitem(int index) { }

	private byte getitemcopy(int index) { }

	private override IEnumerator<Byte> global::System.Collections.Generic.IEnumerable<System.Byte>.GetEnumerator() { }

	private override IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { }

	public override int IndexOf(byte value) { }

	public override void Insert(int index, byte x) { }

	public override bool Remove(byte value) { }

	public override void RemoveAt(int index) { }

	public override void set_Item(int index, byte value) { }

	private void setitem(int index, byte val) { }

	private uint size() { }

}
