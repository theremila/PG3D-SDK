//Type is in global namespace

internal sealed class WidgetSizeByAspecRatio : PGBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Action<UIRect> <>9__10_2; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal void 丞丑丒丂专万丗丛万(UIRect x) { }

	}

	private struct RatioSettings
	{
		public 丘丑丘万丟万丂丏丘 aspectRatio; //Field offset: 0x0
		public int width; //Field offset: 0x4
		public int height; //Field offset: 0x8

	}

	[CompilerGenerated]
	private sealed class 丏丗东与丅与丗三业
	{
		public 丘丑丘万丟万丂丏丘 ratio; //Field offset: 0x10

		public 丏丗东与丅与丗三业() { }

		internal bool 丕世七丒丒专丌一丗(RatioSettings x) { }

		internal bool 丝丅丑丒丂且上业丅(RatioSettings x) { }

	}

	[SerializeField]
	private List<RatioSettings> _settings; //Field offset: 0x50
	internal UIWidget 且不丂万丕一丌丐丕; //Field offset: 0x58
	[SerializeField]
	private List<UIRect> _anchoredRects; //Field offset: 0x60
	[SerializeField]
	private WidgetLayout widgetLayout; //Field offset: 0x68
	[SerializeField]
	private WidgetLayoutConstrained widgetLayoutConstrained; //Field offset: 0x70

	internal UIWidget 丂丛丛七丈丌丕业丐
	{
		internal get { } //Length: 141
		internal set { } //Length: 13
	}

	public WidgetSizeByAspecRatio() { }

	private void OnEnable() { }

	internal void 丏世三东丈丕丐丂世(UIWidget 丞丟丟上七丗不下丐) { }

	internal UIWidget 业丒一业丙丅丆丙一() { }

	internal void 丝丛丌东上丙业七东() { }

}
