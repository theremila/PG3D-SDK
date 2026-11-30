namespace Cysharp.Threading.Tasks.CompilerServices;

internal interface IStateMachineRunnerPromise : IUniTaskSource<T>, IUniTaskSource
{

	public Action MoveNext
	{
		 get { } //Length: 0
	}

	public UniTask<T> Task
	{
		 get { } //Length: 0
	}

	public Action get_MoveNext() { }

	public UniTask<T> get_Task() { }

	public void SetException(Exception exception) { }

	public void SetResult(T result) { }

}
