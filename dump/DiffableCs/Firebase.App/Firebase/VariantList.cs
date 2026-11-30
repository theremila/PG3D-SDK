namespace Firebase;

[DefaultMember("Item")]
internal class VariantList : IDisposable, IEnumerable, IEnumerable<Variant>
{
	internal sealed class VariantListEnumerator : IEnumerator, IEnumerator<Variant>, IDisposable
	{
		private VariantList collectionRef; //Field offset: 0x10
		private int currentIndex; //Field offset: 0x18
		private object currentObject; //Field offset: 0x20
		private int currentSize; //Field offset: 0x28

		public override Variant Current
		{
			 get { } //Length: 351
		}

		private override object global::System.Collections.IEnumerator.Current
		{
			private get { } //Length: 351
		}

		public VariantListEnumerator(VariantList collection) { }

		public override void Dispose() { }

		public override Variant get_Current() { }

		private override object global::System.Collections.IEnumerator.get_Current() { }

		public override bool MoveNext() { }

		public override void Reset() { }

	}

	private HandleRef swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x20

	public int Count
	{
		 get { } //Length: 291
	}

	public Variant Item
	{
		 get { } //Length: 394
	}

	internal VariantList(IntPtr cPtr, bool cMemoryOwn) { }

	public VariantList() { }

	public void Add(Variant x) { }

	public override void Dispose() { }

	public override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public int get_Count() { }

	public Variant get_Item(int index) { }

	internal static HandleRef getCPtr(VariantList obj) { }

	private Variant getitem(int index) { }

	private override IEnumerator<Variant> global::System.Collections.Generic.IEnumerable<Firebase.Variant>.GetEnumerator() { }

	private override IEnumerator global::System.Collections.IEnumerable.GetEnumerator() { }

	private uint size() { }

}
