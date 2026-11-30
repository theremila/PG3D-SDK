namespace PuppeteerSharp;

internal class ScreenshotOptions
{
	private static readonly Dictionary<String, Nullable`1<ScreenshotType>> _extensionScreenshotTypeMap; //Field offset: 0x0
	[CompilerGenerated]
	private Clip <Clip>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <FullPage>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <OmitBackground>k__BackingField; //Field offset: 0x19
	[CompilerGenerated]
	private Nullable<ScreenshotType> <Type>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private Nullable<Int32> <Quality>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private bool <BurstMode>k__BackingField; //Field offset: 0x2C

	[JsonIgnore]
	public bool BurstMode
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Clip Clip
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool FullPage
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool OmitBackground
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Nullable<Int32> Quality
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Nullable<ScreenshotType> Type
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	private static ScreenshotOptions() { }

	public ScreenshotOptions() { }

	[CompilerGenerated]
	public bool get_BurstMode() { }

	[CompilerGenerated]
	public Clip get_Clip() { }

	[CompilerGenerated]
	public bool get_FullPage() { }

	[CompilerGenerated]
	public bool get_OmitBackground() { }

	[CompilerGenerated]
	public Nullable<Int32> get_Quality() { }

	[CompilerGenerated]
	public Nullable<ScreenshotType> get_Type() { }

	[CompilerGenerated]
	public void set_BurstMode(bool value) { }

	[CompilerGenerated]
	public void set_FullPage(bool value) { }

	[CompilerGenerated]
	public void set_Quality(Nullable<Int32> value) { }

	[CompilerGenerated]
	public void set_Type(Nullable<ScreenshotType> value) { }

}
