namespace Cysharp.Threading.Tasks;

[AsyncMethodBuilder(typeof(AsyncUniTaskMethodBuilder`1))]
[IsReadOnly]
public struct UniTask
{
	[IsReadOnly]
	internal struct Awaiter : ICriticalNotifyCompletion
	{
		private readonly UniTask<T> task; //Field offset: 0x0

		public bool IsCompleted
		{
			[DebuggerHidden]
			 get { } //Length: 110
		}

		[DebuggerHidden]
		public Awaiter(in UniTask<T>& task) { }

		[DebuggerHidden]
		public bool get_IsCompleted() { }

		[DebuggerHidden]
		public T GetResult() { }

		[DebuggerHidden]
		public void SourceOnCompleted(Action<Object> continuation, object state) { }

		[DebuggerHidden]
		public override void UnsafeOnCompleted(Action continuation) { }

	}

	private readonly IUniTaskSource<T> source; //Field offset: 0x0
	private readonly T result; //Field offset: 0x0
	private readonly short token; //Field offset: 0x0

	public UniTaskStatus Status
	{
		[DebuggerHidden]
		 get { } //Length: 81
	}

	[DebuggerHidden]
	public UniTask`1(T result) { }

	[DebuggerHidden]
	public UniTask`1(IUniTaskSource<T> source, short token) { }

	[DebuggerHidden]
	public UniTaskStatus get_Status() { }

	[DebuggerHidden]
	public Awaiter<T> GetAwaiter() { }

	public virtual string ToString() { }

}
