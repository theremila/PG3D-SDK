namespace FluentValidation.Internal;

internal class TrackingCollection : IEnumerable<T>, IEnumerable
{
	private class EventDisposable : IDisposable
	{
		private readonly TrackingCollection<T> parent; //Field offset: 0x0
		private readonly Action<T> handler; //Field offset: 0x0

		public EventDisposable(TrackingCollection<T> parent, Action<T> handler) { }

		public override void Dispose() { }

	}

	private readonly List<T> _innerCollection; //Field offset: 0x0
	[CompilerGenerated]
	private Action<T> ItemAdded; //Field offset: 0x0
	private Action<T> _capture; //Field offset: 0x0

	public event Action<T> ItemAdded
	{
		[CompilerGenerated]
		 add { } //Length: 192
		[CompilerGenerated]
		 remove { } //Length: 192
	}

	public TrackingCollection`1() { }

	public void Add(T item) { }

	[CompilerGenerated]
	public void add_ItemAdded(Action<T> value) { }

	public override IEnumerator<T> GetEnumerator() { }

	public IDisposable OnItemAdded(Action<T> onItemAdded) { }

	[CompilerGenerated]
	public void remove_ItemAdded(Action<T> value) { }

	private override IEnumerator System.Collections.IEnumerable.GetEnumerator() { }

}
