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

		internal void 丏业丆丌丘下世不丄(UIRect x) { }

	}

	private struct RatioSettings
	{
		public 丁丞丗丐丟丛丂丅丟 aspectRatio; //Field offset: 0x0
		public int width; //Field offset: 0x4
		public int height; //Field offset: 0x8

	}

	[CompilerGenerated]
	private sealed class 丁上丁丆不世丌且丄
	{
		public 丁丞丗丐丟丛丂丅丟 ratio; //Field offset: 0x10

		public 丁上丁丆不世丌且丄() { }

		internal bool 丄三丗丟不丟丆丐丝(RatioSettings x) { }

		internal bool 丄丌上丞上丟丑一丌(RatioSettings x) { }

	}

	[SerializeField]
	private List<RatioSettings> _settings; //Field offset: 0x50
	internal UIWidget 丛且丞七丈丑七东业; //Field offset: 0x58
	[SerializeField]
	private List<UIRect> _anchoredRects; //Field offset: 0x60
	[SerializeField]
	private WidgetLayout widgetLayout; //Field offset: 0x68
	[SerializeField]
	private WidgetLayoutConstrained widgetLayoutConstrained; //Field offset: 0x70

	internal UIWidget 丟丒下业且丐上丌丂
	{
		internal get { } //Length: 141
		internal set { } //Length: 13
	}

	public WidgetSizeByAspecRatio() { }

	private void OnEnable() { }

	internal UIWidget 丌丘丞七专丌东世丅() { }

	internal void 专丂下且专丌且丑丐() { }

	internal void 丟丈三丐丙丅专专丈(UIWidget 丞丟丙丅下万丒丙七) { }

}
