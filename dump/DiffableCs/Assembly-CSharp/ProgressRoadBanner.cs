//Type is in global namespace

internal sealed class ProgressRoadBanner : BannerWindowWithBack
{
	private enum 与东不丒丂万不丌丟 : int
	{
		None = 0,
		GamePause = 1,
		Map = 2,
		Chat = 3,
	}

	[CompilerGenerated]
	private static Action 丞与丕丙上专不丗丗; //Field offset: 0x0
	[SerializeField]
	private ProgressRoadView progressRoadView; //Field offset: 0x1A8
	[SerializeField]
	private GameObject backButton; //Field offset: 0x1B0
	[SerializeField]
	private GameObject continueButtonForTutor; //Field offset: 0x1B8
	private 丌丞丒丑丞丘下丛丘 丗与丝丑七丘丁丘丂; //Field offset: 0x1C0
	private 与东不丒丂万不丌丟 业丂业丙丟世丌专丗; //Field offset: 0x1C8
	private bool 下丌万与丞丙上不东; //Field offset: 0x1CC

	internal static event Action 丞与丕丙上专不丗丗
	{
		[CompilerGenerated]
		internal add { } //Length: 180
		[CompilerGenerated]
		internal remove { } //Length: 180
	}

	public ProgressRoadBanner() { }

	public virtual void Back() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual void Show() { }

	public void U_ContinueTutor() { }

	private void 丄专七丁丕丞丐世丒() { }

	[CompilerGenerated]
	internal static void 万且三专丒丂世三三(Action 丞丟丙丅下万丒丙七) { }

	protected virtual void 三丂一丑业专丒上丄() { }

	[CompilerGenerated]
	internal static void 不专三丘上万丑东七(Action 丞丟丙丅下万丒丙七) { }

	private void 丛与丏万丕七丘丘丄() { }

}
