namespace HuaweiMobileServices.Ads;

public class SplashAd : JavaObjectWrapper
{
	internal enum SplashAdOrientation : int
	{
		LANDSCAPE = 0,
		PORTRAIT = 1,
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string <AdId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string <Title>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string <SubText>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Texture2D <Icon>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private SplashAdOrientation <Orientation>k__BackingField; //Field offset: 0x38

	public string AdId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Texture2D Icon
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public SplashAdOrientation Orientation
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string SubText
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public string Title
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public SplashAd(AndroidJavaObject javaObject) { }

	public SplashAd() { }

	[CompilerGenerated]
	public string get_AdId() { }

	[CompilerGenerated]
	public Texture2D get_Icon() { }

	[CompilerGenerated]
	public SplashAdOrientation get_Orientation() { }

	[CompilerGenerated]
	public string get_SubText() { }

	[CompilerGenerated]
	public string get_Title() { }

	public void LoadAd(AdParam adParam) { }

	[CompilerGenerated]
	public void set_AdId(string value) { }

	[CompilerGenerated]
	public void set_Icon(Texture2D value) { }

	[CompilerGenerated]
	public void set_Orientation(SplashAdOrientation value) { }

	[CompilerGenerated]
	public void set_SubText(string value) { }

	[CompilerGenerated]
	public void set_Title(string value) { }

	public void SetSplashAdDisplayListener(SplashAdDisplayListener listener) { }

	public void SetSplashAdLoadListener(SplashAdLoadListener listener) { }

}
