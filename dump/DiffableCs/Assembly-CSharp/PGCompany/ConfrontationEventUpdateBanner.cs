namespace PGCompany;

internal sealed class ConfrontationEventUpdateBanner : BannerWindowWithBack
{
	[Header("Presentation")]
	[SerializeField]
	private GameObject _state_Presentation; //Field offset: 0x1A8
	[SerializeField]
	private TimerUI presentationTimer; //Field offset: 0x1B0
	[Header("Start")]
	[SerializeField]
	private GameObject _state_Start; //Field offset: 0x1B8
	[SerializeField]
	private TimerUI startTimer; //Field offset: 0x1C0
	[Header("About To End")]
	[SerializeField]
	private GameObject _state_AboutEnd; //Field offset: 0x1C8
	[SerializeField]
	private TimerUI aboutToEndTimer; //Field offset: 0x1D0
	[SerializeField]
	private InventoryItemView aboutToEndItemView; //Field offset: 0x1D8
	[Header("End")]
	[SerializeField]
	private GameObject _state_End; //Field offset: 0x1E0
	[SerializeField]
	private InventoryItemView endItemView; //Field offset: 0x1E8
	[Header("End")]
	[SerializeField]
	private GameObject _state_Reward; //Field offset: 0x1F0
	[SerializeField]
	private UILabel _labelLeaderboardPoints; //Field offset: 0x1F8
	[Header("End All Rewards Collected")]
	[SerializeField]
	private GameObject _state_EndAllRewardCollected; //Field offset: 0x200
	[Header("Last Chance")]
	[SerializeField]
	private GameObject _state_LastChanceGiveRewards; //Field offset: 0x208
	[SerializeField]
	private ScrollViewHelper scrollViewHelper; //Field offset: 0x210
	[SerializeField]
	private ItemListUI itemListUi; //Field offset: 0x218
	protected IDisposable 上丛丅三丏下丁丁万; //Field offset: 0x220

	public ConfrontationEventUpdateBanner() { }

	public virtual void Back() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual void Show() { }

	public void U_GiveRewards() { }

	public void U_GoToEvent() { }

	public void U_ShowReward() { }

	private void 丂丑丙七丛不丑丌丁() { }

	private void 丅上丗丏万下丐丐丐() { }

	private void 万业上丆三丕丂一丝() { }

	private void 丈丕丙丑丑丈丌丛万() { }

	private void 上一不不专丂丄丌上() { }

	private void 丑丛丒七七专且三丞() { }

}
