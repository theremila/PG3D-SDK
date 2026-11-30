//Type is in global namespace

internal sealed class ProgressRoadBanner : BannerWindowWithBack
{
	private enum 丌丑丙上且丙丟丁丅 : int
	{
		None = 0,
		GamePause = 1,
		Map = 2,
		Chat = 3,
	}

	[CompilerGenerated]
	private static Action 丐丄一东丄丕与下七; //Field offset: 0x0
	[SerializeField]
	private ProgressRoadView progressRoadView; //Field offset: 0x1A8
	[SerializeField]
	private GameObject backButton; //Field offset: 0x1B0
	[SerializeField]
	private GameObject continueButtonForTutor; //Field offset: 0x1B8
	private 三丑丐丈丂丛不丆且 丗三丗丈丛丘丒三万; //Field offset: 0x1C0
	private 丌丑丙上且丙丟丁丅 东与丑一三丘丝丏丁; //Field offset: 0x1C8
	private bool 丛丅与丆丑丈一丟专; //Field offset: 0x1CC

	internal static event Action 丐丄一东丄丕与下七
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

	protected virtual void 丆一丟万丗丗丐一丘() { }

	[CompilerGenerated]
	internal static void 万丛丑丌丘丞丟丝丘(Action 丞丟丟上七丗不下丐) { }

	private void 丕业与丈丗丐丘丞丐() { }

	[CompilerGenerated]
	internal static void 世万丛丌东丘丑七丂(Action 丞丟丟上七丗不下丐) { }

	private void 东万七东丏丒三专丞() { }

}
