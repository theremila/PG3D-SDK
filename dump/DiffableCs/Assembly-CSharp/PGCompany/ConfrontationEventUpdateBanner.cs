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
	protected IDisposable 世丒世上丈三丆七上; //Field offset: 0x220

	public ConfrontationEventUpdateBanner() { }

	public virtual void Back() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public virtual void Show() { }

	public void U_GiveRewards() { }

	public void U_GoToEvent() { }

	public void U_ShowReward() { }

	private void 丈丌丘专且万业与三() { }

	private void 三且丂丑丛万七下丟() { }

	private void 不丁丏丆专与丛三丞() { }

	private void 丏下一且下丛丂专丌() { }

	private void 世丌三丂丝丅丘下不() { }

	private void 丟专下上专丛丕丆专() { }

}
