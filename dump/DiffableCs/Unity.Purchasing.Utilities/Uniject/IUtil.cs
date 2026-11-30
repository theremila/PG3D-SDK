namespace Uniject;

internal interface IUtil
{

	public event Action<Boolean> focusChanged
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public string gameVersion
	{
		 get { } //Length: 0
	}

	public string unityVersion
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_focusChanged(Action<Boolean> value) { }

	public string get_gameVersion() { }

	public string get_unityVersion() { }

	public object InitiateCoroutine(IEnumerator start) { }

	public void OpenURL(string url) { }

	[CompilerGenerated]
	public void remove_focusChanged(Action<Boolean> value) { }

	public void RunOnMainThread(Action runnable) { }

}
