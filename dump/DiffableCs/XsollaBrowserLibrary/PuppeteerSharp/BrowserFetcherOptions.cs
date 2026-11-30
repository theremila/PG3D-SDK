namespace PuppeteerSharp;

internal class BrowserFetcherOptions
{
	internal sealed class CustomFileDownloadAction : MulticastDelegate
	{

		public CustomFileDownloadAction(object object, IntPtr method) { }

		public override Task Invoke(string address, string fileName) { }

	}

	[CompilerGenerated]
	private Product <Product>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Nullable<Platform> <Platform>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private string <Path>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private string <Host>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private CustomFileDownloadAction <CustomFileDownload>k__BackingField; //Field offset: 0x30

	public CustomFileDownloadAction CustomFileDownload
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string Host
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public string Path
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public Nullable<Platform> Platform
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public Product Product
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public BrowserFetcherOptions() { }

	[CompilerGenerated]
	public CustomFileDownloadAction get_CustomFileDownload() { }

	[CompilerGenerated]
	public string get_Host() { }

	[CompilerGenerated]
	public string get_Path() { }

	[CompilerGenerated]
	public Nullable<Platform> get_Platform() { }

	[CompilerGenerated]
	public Product get_Product() { }

	[CompilerGenerated]
	public void set_Path(string value) { }

	[CompilerGenerated]
	public void set_Platform(Nullable<Platform> value) { }

	[CompilerGenerated]
	public void set_Product(Product value) { }

}
