//Type is in global namespace

public sealed class PurchaseProgressBanner : BannerWindowWithBack
{
	public enum 丏丏丁不下专且丆东 : int
	{
		None = 0,
		Confirming = 1,
		Failed = 2,
	}

	[CompilerGenerated]
	private sealed class 丐丞万上丏丐丈不丌
	{
		public Action handler; //Field offset: 0x10

		public 丐丞万上丏丐丈不丌() { }

		internal void 丒丆丌与业丑世丈丙(object _, EventArgs _) { }

	}

	[SerializeField]
	private string _confirmingTitleTerm; //Field offset: 0x1A8
	[SerializeField]
	private string _confirmingTextTerm; //Field offset: 0x1B0
	[SerializeField]
	private string _failedTitleTerm; //Field offset: 0x1B8
	[SerializeField]
	private string _failedTextTerm; //Field offset: 0x1C0
	[SerializeField]
	private UILabel[] _headerLabels; //Field offset: 0x1C8
	[SerializeField]
	private UILabel[] _descriptionLabels; //Field offset: 0x1D0
	[SerializeField]
	private GameObject _spinnerBar; //Field offset: 0x1D8
	[SerializeField]
	private GameObject _spinnerDots; //Field offset: 0x1E0
	[SerializeField]
	private GameObject _attention; //Field offset: 0x1E8
	[SerializeField]
	private ButtonHandler _tryAgainButton; //Field offset: 0x1F0
	[SerializeField]
	private ButtonHandler _closeButton; //Field offset: 0x1F8
	[SerializeField]
	private ButtonHandler _keepPlayingButton; //Field offset: 0x200
	private Action 丈丆丈丝丘丟万丝丞; //Field offset: 0x208
	private Action 丗丅专下业丏丏丗七; //Field offset: 0x210
	private bool 东万丐一丒丌丑三七; //Field offset: 0x218
	[CompilerGenerated]
	private 丏丏丁不下专且丆东 <丄专东丗与业专丛丙>k__BackingField; //Field offset: 0x21C

	internal 丏丏丁不下专且丆东 丏丈世丟丑丑丟丅上
	{
		[CompilerGenerated]
		internal get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public PurchaseProgressBanner() { }

	protected virtual void Awake() { }

	public virtual void Back() { }

	private void 丅丝丛丏一丌下下世(Action 东七下丆且丗东丏丞) { }

	[CompilerGenerated]
	private void 丆七丒且丗不上丞万(丏丏丁不下专且丆东 丞丟丙丅下万丒丙七) { }

	[CompilerGenerated]
	internal 丏丏丁不下专且丆东 万不丆丌丛丙且下专() { }

	private void 专丗丘丟东丛业丗世(ButtonHandler 丑丑东且上不丅丛丙, Action 万丒下丒且丌业万七) { }

	private void 丗丂丈上东丞丂丗丞() { }

	private static void 且丏与下丁丆丏丅七(UILabel[] 上上业丟丌丒专与丁, string 丒下丏丅丝世丗丟丂) { }

	private void 丕一丞丗丈专丅专业() { }

	internal void 丕丟万三丅丏丅丙丙() { }

	internal void 世丅专与且万丌丗七(Action 丂丆上丄业丟三且万, Action 丄丟上丘丗下丟丁一) { }

	internal void 丙丝丈丈丏与丟且七() { }

	private void 丛丙丅业东万业万三() { }

}
