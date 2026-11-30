namespace Uniject;

internal interface IThreadUtils
{

	public bool IsRunningOnMainThread
	{
		 get { } //Length: 0
	}

	public bool get_IsRunningOnMainThread() { }

	public Task PostAsync(Action action) { }

}
