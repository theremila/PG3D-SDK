//Type is in global namespace

internal sealed class PixelPassView : PGBehaviour
{
	public class ViewSettings
	{
		[SerializeField]
		internal 丘丑丘万丟万丂丏丘 aspectRatio; //Field offset: 0x10
		[SerializeField]
		internal float pagesScrollScale; //Field offset: 0x14
		[SerializeField]
		internal int mainViewHeight; //Field offset: 0x18
		[SerializeField]
		internal int buttonsPosition; //Field offset: 0x1C

		public ViewSettings() { }

	}

	[CompilerGenerated]
	private sealed class 丐世东专东丛丌丒不
	{
		public 丛东丆丈东丞丄丛不 viewParams; //Field offset: 0x10

		public 丐世东专东丛丌丒不() { }

		internal bool 世上丑丗世且丈不一(丂七丙丟丛东丄丑丑 itemParams) { }

	}

	[CompilerGenerated]
	private sealed class 丘丄丂丅世下丆上丛
	{
		public 丞丂七丄且三专丒东 level; //Field offset: 0x10

		public 丘丄丂丅世下丆上丛() { }

		internal bool 丌丙丕丈丄丙一丂丟(专下丞丞丅下三万丟 x) { }

	}

	private static PixelPassView 丑丝丈下下下丁丗丒; //Field offset: 0x0
	private 丕丝丙七且丝丐业一 与万三丈丂丄丐丗丈; //Field offset: 0x50
	[CompilerGenerated]
	private Action 专丘丝丅丘丄七丟世; //Field offset: 0x58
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
	private 丒丏专下一丅丆上丐 丗丄丅丛与下丑丛丆; //Field offset: 0x120
	internal 丛东丆丈东丞丄丛不 且丐丆丕上专丝下上; //Field offset: 0x128
	private bool 丘且丟万丌丘七丛丗; //Field offset: 0x130
	private IDisposable 丁丌业丌万丌丗丗丑; //Field offset: 0x138
	private PresentationView 丛丐一不下丄下丁万; //Field offset: 0x140
	[SerializeField]
	private GameObject _mainContainer; //Field offset: 0x148
	[SerializeField]
	private GameObject _presentationContainer; //Field offset: 0x150
	[SerializeField]
	private GameObject precentationButton; //Field offset: 0x158
	private 专上一丒专丗丟丙丘 丞七丁丁东丙三丘七; //Field offset: 0x160

	internal event Action 专丘丝丅丘丄七丟世
	{
		[CompilerGenerated]
		internal add { } //Length: 158
		[CompilerGenerated]
		internal remove { } //Length: 158
	}

	internal bool 七丒丆世万丆丆业与
	{
		internal get { } //Length: 186
	}

	private 丕丝丙七且丝丐业一 丏丒丙丅丐丙丑丟丌
	{
		private get { } //Length: 186
	}

	internal static PixelPassView 丒丘丆丒丟丕万东东
	{
		internal get { } //Length: 54
	}

	internal static 且世丄三丈世上不一 丛三丐丘丝丆丕丌不
	{
		internal get { } //Length: 233
	}

	internal 丒丏专下一丅丆上丐 丝业一丁丗丆丘丌下
	{
		internal get { } //Length: 8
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

	private bool 一不七丐丏七世世世() { }

	internal bool 丁丌丏与丙东丐丑丝() { }

	internal void 丂丗不世丂万丒丑东(PixelPassLevelView 上丆丂丁与且丞三东) { }

	private void 丂丕丘丅丕丝丛丆丐(丛东丆丈东丞丄丛不 丑丘业业且丐丕不三 = null) { }

	[CompilerGenerated]
	private void 丂丙丕与丆丕不上上() { }

	private void 七丄丑一丟丅丛丂丑() { }

	private void 丄丑丆三世丂丝丁丛() { }

	private void 丅一丌丈丅丗一业丏(丝万丗丆丂丐丂丏丟 上东丄世丂丁七丈丝) { }

	private void 丅上上丅丒丏丈七一() { }

	private void 丈丙丞丟丒一专七丕() { }

	private void 丈丝丌丐丌专七业丈() { }

	[CompilerGenerated]
	internal void 三丏七丈丝丂七丌丏(Action 丞丟丟上七丗不下丐) { }

	internal void 三专三不不与丈丗丈() { }

	internal void 上丐丌丛丁丐一丂丐() { }

	internal bool 上丞东丁丛一丟丄东() { }

	private void 下上丏丕丂下丙丏丈() { }

	private void 丌丐丅万一世丐丘丞() { }

	private void 丏丗上不丌丌世丁丛() { }

	private 丕丝丙七且丝丐业一 丐丌上东丙丗东丘七() { }

	internal static PixelPassView 丑下与丕一丈丅丁丛() { }

	private void 丑不丕丕丄与丄七业() { }

	private void 丒丂万下丘丑世下且() { }

	private void 且丅丒丕七专上上丁() { }

	private void 且丞丂三不丞世与丂(丛东丆丈东丞丄丛不 丑丘业业且丐丕不三 = null) { }

	private void 丕丏丟丄专丆丄专丝() { }

	internal 丒丏专下一丅丆上丐 丕丒专丄且七丁丞丛() { }

	internal void 丙一丈丞上万丑业丝(丒丏专下一丅丆上丐 丞东万业且业丙丂丒 = null, 丛东丆丈东丞丄丛不 丑丘业业且丐丕不三 = null) { }

	internal void 丙三三丁丕业丄业万(string 与七万丘且上丅丘丌) { }

	[CompilerGenerated]
	internal void 业下丟丒东丐业丙业(Action 丞丟丟上七丗不下丐) { }

	private void 东丒丘三丙七专丞丅() { }

	internal static 且世丄三丈世上不一 丟丄一丕一丂丘一丕() { }

	private void 丟东丘丞万丌万丗丟(与丝一七万丏与东丑 不世下丁丑丕丅三上) { }

}
