//Type is in global namespace

internal sealed class PixelPassView : PGBehaviour
{
	public class ViewSettings
	{
		[SerializeField]
		internal 丁丞丗丐丟丛丂丅丟 aspectRatio; //Field offset: 0x10
		[SerializeField]
		internal float pagesScrollScale; //Field offset: 0x14
		[SerializeField]
		internal int mainViewHeight; //Field offset: 0x18
		[SerializeField]
		internal int buttonsPosition; //Field offset: 0x1C

		public ViewSettings() { }

	}

	[CompilerGenerated]
	private sealed class 三且丌且丛丆丏丁万
	{
		public 丅丝丏不丙丗与丒专 level; //Field offset: 0x10

		public 三且丌且丛丆丏丁万() { }

		internal bool 专丐丛丈丙业丕丌与(丌丙东丒丏丁业丙专 x) { }

	}

	[CompilerGenerated]
	private sealed class 上丝丞上万东丛丒业
	{
		public 与丄丄下不丌与丐丈 viewParams; //Field offset: 0x10

		public 上丝丞上万东丛丒业() { }

		internal bool 丈丞丑丏丝丕三世一(上丕丂业丈丐七丆上 itemParams) { }

	}

	private static PixelPassView 丛丗丝丌丒专丘丏丂; //Field offset: 0x0
	private 丈丐丑丐丞丄世丞丕 丄丛不上不丗且丞丄; //Field offset: 0x50
	[CompilerGenerated]
	private Action 丆丈丟丅丏上丌万不; //Field offset: 0x58
	[SerializeField]
	private GameObject dev; //Field offset: 0x60
	[SerializeField]
	internal PixelPassRewardsLineView rewardsLineView; //Field offset: 0x68
	[SerializeField]
	private PixelPassTaskListView taskListView; //Field offset: 0x70
	[SerializeField]
	private PixelPassElitTasksList elitTaskListView; //Field offset: 0x78
	[SerializeField]
	private PixelPassEliteTaskGiveRewardView eliteTaskGiveRewardView; //Field offset: 0x80
	[SerializeField]
	private bool alwaysCloseBannerOnBack; //Field offset: 0x88
	[SerializeField]
	private PixelPassMigrationBanner migrationBanner; //Field offset: 0x90
	[SerializeField]
	private PixelPassBuyPremium buyPremiumView; //Field offset: 0x98
	[SerializeField]
	private PixelPassBuyPremiumBanner buyPremiumBanner; //Field offset: 0xA0
	[SerializeField]
	private PixelPassSeasonEnd seasonEnd; //Field offset: 0xA8
	[SerializeField]
	private TimerUI timerUI; //Field offset: 0xB0
	[SerializeField]
	private GameObject mainHolder; //Field offset: 0xB8
	[SerializeField]
	private GameObject characterHolder; //Field offset: 0xC0
	[SerializeField]
	private StoreCharacterHelper character; //Field offset: 0xC8
	[SerializeField]
	private List<GameObject> enableIfPremium; //Field offset: 0xD0
	[SerializeField]
	private List<GameObject> enableIfNotPremium; //Field offset: 0xD8
	[SerializeField]
	private List<GameObject> enableIfUpgradeSeason; //Field offset: 0xE0
	[SerializeField]
	private List<GameObject> enableIfNotUpgradeSeason; //Field offset: 0xE8
	[SerializeField]
	private List<GameObject> setUILayer; //Field offset: 0xF0
	[SerializeField]
	private List<GameObject> setRocketLayer; //Field offset: 0xF8
	[SerializeField]
	private GuiApplyersGroup applyersGroup; //Field offset: 0x100
	[SerializeField]
	private BankBannersHolder bannersHolder; //Field offset: 0x108
	[SerializeField]
	private GameObject upgradePixelPassAnimation; //Field offset: 0x110
	[SerializeField]
	private float upgradePixelPassAnimationDuration; //Field offset: 0x118
	private 丕丞丙丆专七且丁丝 丈丂丞业丑上丞丑丒; //Field offset: 0x120
	internal 与丄丄下不丌与丐丈 丌丈东丞与不丟东三; //Field offset: 0x128
	private bool 与丗世丌万丈三丑丑; //Field offset: 0x130
	private IDisposable 丆丆丙丆东丏丑上丗; //Field offset: 0x138
	private PresentationView 业丆丅丅丂一丁丟丁; //Field offset: 0x140
	[SerializeField]
	private GameObject _mainContainer; //Field offset: 0x148
	[SerializeField]
	private GameObject _presentationContainer; //Field offset: 0x150
	[SerializeField]
	private GameObject precentationButton; //Field offset: 0x158
	private 丗丅丘丕丌丏下上三 丏丙丘三万丙丛东三; //Field offset: 0x160

	internal event Action 丆丈丟丅丏上丌万不
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal static PixelPassView 丑一三丏不丞上丅万
	{
		internal get { } //Length: 54
	}

	internal static 丈丞丑三丄东一丑丐 且万丒且丆丞不上业
	{
		internal get { } //Length: 233
	}

	internal 丕丞丙丆专七且丁丝 丕丌丗丑丅万丗丗且
	{
		internal get { } //Length: 8
	}

	private 丈丐丑丐丞丄世丞丕 东丄三世丙丆丗丈且
	{
		private get { } //Length: 186
	}

	internal bool 东上丛七上丈丟丈万
	{
		internal get { } //Length: 186
	}

	public PixelPassView() { }

	public void DEV_CollecrRewards() { }

	public void DEV_ShowSeasonEnd() { }

	public void EnablePresentation() { }

	private void OnDestroy() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void ShowBuyPremium() { }

	public void U_Back() { }

	public void U_GoToMainStore() { }

	public void U_GoToTicketsBank() { }

	public void U_Quit() { }

	public void U_ShowEliteTaskList() { }

	public void U_ShowRewardList() { }

	public void U_ShowTaskList() { }

	private void 一业丑丒丝丄不丁丁() { }

	private void 丁万丁丁丈不丘七专(丈丆丒丑丅下丁丝丛 丅丙与丈专丑丅丝业) { }

	[CompilerGenerated]
	internal void 丂丁丕丂丌下下丁丝(Action 丞丟丙丅下万丒丙七) { }

	private void 丂丌丝丈丞一下业丟() { }

	private void 丂不业与丈丏丞丟丟() { }

	private void 七与丑丟丑丘丏丒不() { }

	private void 七东丕丈与丕且东三() { }

	internal static 丈丞丑三丄东一丑丐 丄丂世丑丆丙丑丌丛() { }

	private 丈丐丑丐丞丄世丞丕 丄且下三丛不三专丗() { }

	internal bool 丅且丂丒丁丂下丅丄() { }

	private void 丆丅丂七丁与丘丏不() { }

	private void 丆丛世丒丁丆丟丄丒() { }

	private void 万丅丛三丛与丌丟七() { }

	internal void 万丘上万与丁丙且丕(PixelPassLevelView 业丙世丙且丒丐专丏) { }

	private void 三世万专丛与丗且丑(与丄丄下不丌与丐丈 丅不世丛丞丑一丑东 = null) { }

	internal 丕丞丙丆专七且丁丝 下丝丈丂专丗丈丈世() { }

	internal static PixelPassView 丌丗丆丌不丑丝世下() { }

	private void 不世丙丄丘丆七一丂() { }

	private void 丏三业丝丑三业东丙(丝世下丂丈丛丆丄万 上七丒万七丙丙丒丈) { }

	private void 丏世万丕专下丈丑丞(与丄丄下不丌与丐丈 丅不世丛丞丑一丑东 = null) { }

	internal void 丐丄丕专丗丁丁丈丕(string 丕万世丒专丄业不丝) { }

	[CompilerGenerated]
	internal void 丐不丈丈丞丟丈丄与(Action 丞丟丙丅下万丒丙七) { }

	private void 专下丏与丁下万下丈() { }

	[CompilerGenerated]
	private void 丗丑丅丅丟业七丛丌() { }

	private void 且丌丑丌丈丈丙七七() { }

	private void 且丟丙丁丗丏与七丒() { }

	internal void 世丅专与且万丌丗七(丕丞丙丆专七且丁丝 丄与丞七丐丗丆丘丂 = null, 与丄丄下不丌与丐丈 丅不世丛丞丑一丑东 = null) { }

	internal void 丘丗丒专一丐丕世丙() { }

	private bool 丙丈一东业东丄丌东() { }

	internal bool 丛丙丘丆丂三与世丂() { }

	private void 丞丟丆丒三丟丟丙丈() { }

	internal void 丟丘与丘丏世丌丌丙() { }

}
