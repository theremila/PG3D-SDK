namespace Xsolla.Core;

public interface IInAppBrowser
{

	public event Action<String, Action> AlertDialogEvent
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<BrowserCloseInfo> CloseEvent
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<String, Action, Action> ConfirmDialogEvent
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action OpenEvent
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public event Action<String> UrlChangeEvent
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public bool IsOpened
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_AlertDialogEvent(Action<String, Action> value) { }

	[CompilerGenerated]
	public void add_CloseEvent(Action<BrowserCloseInfo> value) { }

	[CompilerGenerated]
	public void add_ConfirmDialogEvent(Action<String, Action, Action> value) { }

	[CompilerGenerated]
	public void add_OpenEvent(Action value) { }

	[CompilerGenerated]
	public void add_UrlChangeEvent(Action<String> value) { }

	public void AddCloseHandler(Action callback) { }

	public void AddInitHandler(Action callback) { }

	public void AddUrlChangeHandler(Action<String> callback) { }

	public void Close(float delay = 0, bool isManually = false) { }

	public bool get_IsOpened() { }

	public void Open(string url) { }

	[CompilerGenerated]
	public void remove_AlertDialogEvent(Action<String, Action> value) { }

	[CompilerGenerated]
	public void remove_CloseEvent(Action<BrowserCloseInfo> value) { }

	[CompilerGenerated]
	public void remove_ConfirmDialogEvent(Action<String, Action, Action> value) { }

	[CompilerGenerated]
	public void remove_OpenEvent(Action value) { }

	[CompilerGenerated]
	public void remove_UrlChangeEvent(Action<String> value) { }

	public void UpdateSize(int width, int height) { }

}
