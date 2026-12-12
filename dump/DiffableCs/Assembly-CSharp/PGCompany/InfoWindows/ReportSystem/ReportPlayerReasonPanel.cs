namespace PGCompany.InfoWindows.ReportSystem;

internal sealed class ReportPlayerReasonPanel : MonoBehaviour
{
	private class Data
	{
		public 丏丝丙不丄与下丞专 type; //Field offset: 0x10
		public string key; //Field offset: 0x18
		public Color color; //Field offset: 0x20

		public Data() { }

	}

	private enum 丏丝丙不丄与下丞专 : int
	{
		None = 0,
		Choose = 1,
		Submit = 2,
	}

	[CompilerGenerated]
	private sealed class 丗丅一万一上七丐专
	{
		public 丏丝丙不丄与下丞专 type; //Field offset: 0x10

		public 丗丅一万一上七丐专() { }

		internal bool 丑七丅不与丑丁丂丅(Data x) { }

	}

	[CompilerGenerated]
	private sealed class 丘且万上丂丘万丐丛
	{
		public Action onClosePanel; //Field offset: 0x10

		public 丘且万上丂丘万丐丛() { }

		internal void 丟丁丅丂丕丛与三丙(object _, EventArgs _) { }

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
	private readonly List<ReportPlayerTogglePanel> 丟丙丘专丟丑丈上丄; //Field offset: 0x70
	private string 丅万一下丟七丂世一; //Field offset: 0x78
	private Action<List`1<String>> 丒与丗与丒丝丞七丅; //Field offset: 0x80
	private bool 丛与丆且专业不丒丑; //Field offset: 0x88

	private bool 丒丘东丒专丕万七丄
	{
		private get { } //Length: 8
		private set { } //Length: 74
	}

	public ReportPlayerReasonPanel() { }

	public void Listen(Action<List`1<String>> 且丏上丆一丏三丆丌, Action 丘丁万世丅丐万丌丞) { }

	public void SetData(IReadOnlyList<丈丄丐业一下丝一且> 且丟一世专丒东丐万, string 上丗一丄三一丂三丐, int 丕丕专东丏专丝丄丝) { }

	public void SetLocalisation(string 丛东丅业丟东丅三一) { }

	private void 七丁丘丘丆丕丟丟丒(丏丝丙不丄与下丞专 丐丄丈业丆七丆不丕) { }

	private void 与与上丑丘一丛丆丂(bool 不不且丗丐与不万业) { }

	private bool 且东专丞丕丐万三丐() { }

	private void 丕丑专丈丗与丏丞丄() { }

	private void 丘上且丘丝丆与丘丄(bool 丞丟丙丅下万丒丙七) { }

	private void 丝三丅丆丕丟一丁丐(IReadOnlyList<丈丄丐业一下丝一且> 且丟一世专丒东丐万) { }

	private void 丟丘三且一下一七七(bool 丞丄丌世丛世世丒一) { }

}
