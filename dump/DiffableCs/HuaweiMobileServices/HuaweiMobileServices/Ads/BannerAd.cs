namespace HuaweiMobileServices.Ads;

public class BannerAd : JavaObjectWrapper
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string <AdId>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <PositionType>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private string <SizeType>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private AdStatusListener <AdStatusListener>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private long <BannerRefresh>k__BackingField; //Field offset: 0x38

	public string AdId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public AdStatusListener AdStatusListener
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public long BannerRefresh
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public int PositionType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string SizeType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public BannerAd(AndroidJavaObject javaObject) { }

	public BannerAd(AdStatusListener AdStatusListener) { }

	public void DestroyBanner() { }

	[CompilerGenerated]
	public string get_AdId() { }

	[CompilerGenerated]
	public AdStatusListener get_AdStatusListener() { }

	[CompilerGenerated]
	public long get_BannerRefresh() { }

	[CompilerGenerated]
	public int get_PositionType() { }

	[CompilerGenerated]
	public string get_SizeType() { }

	public void HideBanner() { }

	public void LoadBanner(AdParam adRequest) { }

	[CompilerGenerated]
	public void set_AdId(string value) { }

	[CompilerGenerated]
	public void set_AdStatusListener(AdStatusListener value) { }

	[CompilerGenerated]
	public void set_BannerRefresh(long value) { }

	[CompilerGenerated]
	public void set_PositionType(int value) { }

	[CompilerGenerated]
	public void set_SizeType(string value) { }

	public void SetBannerRefresh(long value) { }

	public void ShowBanner() { }

}
