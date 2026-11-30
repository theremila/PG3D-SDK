namespace Cysharp.Threading.Tasks;

public class UniTaskCompletionSource : IUniTaskSource
{
	private CancellationToken cancellationToken; //Field offset: 0x10
	private ExceptionHolder exception; //Field offset: 0x18
	private object gate; //Field offset: 0x20
	private Action<Object> singleContinuation; //Field offset: 0x28
	private object singleState; //Field offset: 0x30
	private List<ValueTuple`2<Action`1<Object>, Object>> secondaryContinuationList; //Field offset: 0x38
	private int intStatus; //Field offset: 0x40
	private bool handled; //Field offset: 0x44

	public UniTask Task
	{
		[DebuggerHidden]
		 get { } //Length: 45
	}

	public UniTaskCompletionSource() { }

	[DebuggerHidden]
	public UniTask get_Task() { }

	[DebuggerHidden]
	public override void GetResult(short token) { }

	[DebuggerHidden]
	public override UniTaskStatus GetStatus(short token) { }

	[DebuggerHidden]
	internal void MarkHandled() { }

	[DebuggerHidden]
	public override void OnCompleted(Action<Object> continuation, object state, short token) { }

	[DebuggerHidden]
	public override bool TrySetCanceled(CancellationToken cancellationToken = null) { }

	[DebuggerHidden]
	public override bool TrySetException(Exception exception) { }

	[DebuggerHidden]
	public override bool TrySetResult() { }

	[DebuggerHidden]
	private bool TrySignalCompletion(UniTaskStatus status) { }

	[DebuggerHidden]
	public override UniTaskStatus UnsafeGetStatus() { }

}
