namespace PGCompany.InfoWindows.ReportSystem;

internal sealed class ReportPlayerReasonPanel : MonoBehaviour
{
	private class Data
	{
		public 丒丛丗不丛丞万与业 type; //Field offset: 0x10
		public string key; //Field offset: 0x18
		public Color color; //Field offset: 0x20

		public Data() { }

	}

	[CompilerGenerated]
	private sealed class 丆丈且丞丁不丄丟丌
	{
		public Action onClosePanel; //Field offset: 0x10

		public 丆丈且丞丁不丄丟丌() { }

		internal void 丅丗丙丅与丆丗丈丒(object _, EventArgs _) { }

	}

	[CompilerGenerated]
	private sealed class 上且丌丆丆丁丂三丘
	{
		public 丒丛丗不丛丞万与业 type; //Field offset: 0x10

		public 上且丌丆丆丁丂三丘() { }

		internal bool 丂与丌丌丏丒万丂丕(Data x) { }

	}

	private enum 丒丛丗不丛丞万与业 : int
	{
		None = 0,
		Choose = 1,
		Submit = 2,
	}

	[SerializeField]
	private UILabel playerNameLabel; //Field offset: 0x20
	[SerializeField]
	private UILabel reportLeftCountLabel; //Field offset: 0x28
	[SerializeField]
	private UILabel descriptionLabel; //Field offset: 0x30
	[SerializeField]
	private ButtonHandler closeButton; //Field offset: 0x38
	[SerializeField]
	private UIButton reportButton; //Field offset: 0x40
	[SerializeField]
	private GameObject lockReport; //Field offset: 0x48
	[SerializeField]
	private UIScrollBar scrollBar; //Field offset: 0x50
	[SerializeField]
	private WidgetLayout parentLayout; //Field offset: 0x58
	[SerializeField]
	private ReportPlayerTogglePanel togglePanelTemplate; //Field offset: 0x60
	[Header("Settings")]
	[SerializeField]
	private Data[] settings; //Field offset: 0x68
	private readonly List<ReportPlayerTogglePanel> 丕世一上丈丏上且不; //Field offset: 0x70
	private string 丌丝万七不万万七三; //Field offset: 0x78
	private Action<List`1<String>> 东下丂丙与世不丝丄; //Field offset: 0x80
	private bool 不丟三丛丙丈下丞不; //Field offset: 0x88

	private bool 且丄丗丝丒丑一业且
	{
		private get { } //Length: 8
		private set { } //Length: 74
	}

	public ReportPlayerReasonPanel() { }

	public void Listen(Action<List`1<String>> 丛三丘业丄一丄丁丑, Action 丈丝万丝丝世丆专一) { }

	public void SetData(IReadOnlyList<丒丑三一丗专丒丗与> 丏下丝丗专与业下丐, string 丑丏丝丛丌东丄丛丁, int 不业丄三且东万与七) { }

	public void SetLocalisation(string 丅世且七七丌丗丆一) { }

	private void 万专一东且东且丝丛(bool 丐丘丗三七与世丁一) { }

	private void 丏丛七且丘丌丙丕丛(IReadOnlyList<丒丑三一丗专丒丗与> 丏下丝丗专与业下丐) { }

	private void 丗三不丏不丌丆且丒(bool 且且丏丈丟专不丝下) { }

	private void 丗丗丅丕丝丆世东三(bool 丞丟丟上七丗不下丐) { }

	private void 丗且世丈丒万丌专丅() { }

	private void 东丛世丑丄世丈丌专(丒丛丗不丛丞万与业 专万丁丌且丌万丟丘) { }

	private bool 丟一丅丈业丗丅一丌() { }

}
