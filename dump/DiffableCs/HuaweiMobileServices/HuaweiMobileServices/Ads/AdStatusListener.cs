namespace HuaweiMobileServices.Ads;

public class AdStatusListener : AndroidJavaProxy
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		public AdLoadErrorCodeEventArgs args; //Field offset: 0x10
		public AdStatusListener <>4__this; //Field offset: 0x18

		public <>c__DisplayClass23_0() { }

		internal void <onAdFailed>b__0() { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private EventHandler<EventArgs> mOnAdClosed; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private EventHandler<AdLoadErrorCodeEventArgs> mOnAdFailed; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private EventHandler<EventArgs> mOnAdLeftApp; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private EventHandler<EventArgs> mOnAdOpened; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private EventHandler<EventArgs> mOnAdLoaded; //Field offset: 0x40
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private EventHandler<EventArgs> mOnAdClicked; //Field offset: 0x48
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private EventHandler<EventArgs> mOnAdImpression; //Field offset: 0x50

	public event EventHandler<EventArgs> mOnAdClicked
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event EventHandler<EventArgs> mOnAdClosed
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event EventHandler<AdLoadErrorCodeEventArgs> mOnAdFailed
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event EventHandler<EventArgs> mOnAdImpression
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event EventHandler<EventArgs> mOnAdLeftApp
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event EventHandler<EventArgs> mOnAdLoaded
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public event EventHandler<EventArgs> mOnAdOpened
	{
		[CompilerGenerated]
		 add { } //Length: 172
		[CompilerGenerated]
		 remove { } //Length: 172
	}

	public AdStatusListener() { }

	[CompilerGenerated]
	private void <onAdClicked>b__27_0() { }

	[CompilerGenerated]
	private void <onAdClosed>b__22_0() { }

	[CompilerGenerated]
	private void <onAdImpression>b__28_0() { }

	[CompilerGenerated]
	private void <onAdLeave>b__24_0() { }

	[CompilerGenerated]
	private void <onAdLoaded>b__26_0() { }

	[CompilerGenerated]
	private void <onAdOpened>b__25_0() { }

	[CompilerGenerated]
	public void add_mOnAdClicked(EventHandler<EventArgs> value) { }

	[CompilerGenerated]
	public void add_mOnAdClosed(EventHandler<EventArgs> value) { }

	[CompilerGenerated]
	public void add_mOnAdFailed(EventHandler<AdLoadErrorCodeEventArgs> value) { }

	[CompilerGenerated]
	public void add_mOnAdImpression(EventHandler<EventArgs> value) { }

	[CompilerGenerated]
	public void add_mOnAdLeftApp(EventHandler<EventArgs> value) { }

	[CompilerGenerated]
	public void add_mOnAdLoaded(EventHandler<EventArgs> value) { }

	[CompilerGenerated]
	public void add_mOnAdOpened(EventHandler<EventArgs> value) { }

	public void onAdClicked() { }

	public void onAdClosed() { }

	public void onAdFailed(int errorCode) { }

	public void onAdImpression() { }

	public void onAdLeave() { }

	public void onAdLoaded() { }

	public void onAdOpened() { }

	[CompilerGenerated]
	public void remove_mOnAdClicked(EventHandler<EventArgs> value) { }

	[CompilerGenerated]
	public void remove_mOnAdClosed(EventHandler<EventArgs> value) { }

	[CompilerGenerated]
	public void remove_mOnAdFailed(EventHandler<AdLoadErrorCodeEventArgs> value) { }

	[CompilerGenerated]
	public void remove_mOnAdImpression(EventHandler<EventArgs> value) { }

	[CompilerGenerated]
	public void remove_mOnAdLeftApp(EventHandler<EventArgs> value) { }

	[CompilerGenerated]
	public void remove_mOnAdLoaded(EventHandler<EventArgs> value) { }

	[CompilerGenerated]
	public void remove_mOnAdOpened(EventHandler<EventArgs> value) { }

}
