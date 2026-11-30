namespace Cysharp.Threading.Tasks.CompilerServices;

public struct AsyncUniTaskMethodBuilder
{
	private IStateMachineRunnerPromise<T> runnerPromise; //Field offset: 0x0
	private Exception ex; //Field offset: 0x0
	private T result; //Field offset: 0x0

	public UniTask<T> Task
	{
		[DebuggerHidden]
		 get { } //Length: 457
	}

	[DebuggerHidden]
	public void AwaitUnsafeOnCompleted(ref TAwaiter awaiter, ref TStateMachine stateMachine) { }

	[DebuggerHidden]
	public static AsyncUniTaskMethodBuilder<T> Create() { }

	[DebuggerHidden]
	public UniTask<T> get_Task() { }

	[DebuggerHidden]
	public void SetException(Exception exception) { }

	[DebuggerHidden]
	public void SetResult(T result) { }

	[DebuggerHidden]
	public void SetStateMachine(IAsyncStateMachine stateMachine) { }

	[DebuggerHidden]
	public void Start(ref TStateMachine stateMachine) { }

}
