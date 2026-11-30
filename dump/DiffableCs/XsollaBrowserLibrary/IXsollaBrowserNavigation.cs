//Type is in global namespace

public interface IXsollaBrowserNavigation
{

	public event Action<IXsollaBrowser, String> UrlChangedEvent
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_UrlChangedEvent(Action<IXsollaBrowser, String> value) { }

	public void Back(Action<String> callback = null) { }

	public void GetUrl(Action<String> callback) { }

	[CompilerGenerated]
	public void remove_UrlChangedEvent(Action<IXsollaBrowser, String> value) { }

	public void SetOnAlertListener(Action<Dialog> callback) { }

	public void SetOnPopupListener(Action<String> callback) { }

	public void To(string url, Action<String> callback = null) { }

}
