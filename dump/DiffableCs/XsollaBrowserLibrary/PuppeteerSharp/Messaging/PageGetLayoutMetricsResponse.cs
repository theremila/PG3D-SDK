namespace PuppeteerSharp.Messaging;

internal class PageGetLayoutMetricsResponse
{
	internal class Rect
	{
		[CompilerGenerated]
		private decimal <Width>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private decimal <Height>k__BackingField; //Field offset: 0x20

		public decimal Height
		{
			[CompilerGenerated]
			 get { } //Length: 11
		}

		public decimal Width
		{
			[CompilerGenerated]
			 get { } //Length: 11
		}

		[CompilerGenerated]
		public decimal get_Height() { }

		[CompilerGenerated]
		public decimal get_Width() { }

	}

	[CompilerGenerated]
	private Rect <ContentSize>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private Rect <CssContentSize>k__BackingField; //Field offset: 0x18

	public Rect ContentSize
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Rect CssContentSize
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[CompilerGenerated]
	public Rect get_ContentSize() { }

	[CompilerGenerated]
	public Rect get_CssContentSize() { }

}
