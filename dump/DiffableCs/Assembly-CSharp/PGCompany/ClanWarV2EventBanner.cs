namespace PGCompany;

internal sealed class ClanWarV2EventBanner : BannerWindowWithBack
{
	[SerializeField]
	private GameObject state_EventStart; //Field offset: 0x1A8
	[SerializeField]
	private GameObject state_EventEnd; //Field offset: 0x1B0
	[SerializeField]
	private UILabel stolenFromMyClan; //Field offset: 0x1B8
	[SerializeField]
	private UILabel stolenByMyClan; //Field offset: 0x1C0
	[SerializeField]
	private UILabel savedByMyClan; //Field offset: 0x1C8
	[SerializeField]
	private UILabel totalReward; //Field offset: 0x1D0

	public ClanWarV2EventBanner() { }

	public virtual void Back() { }

	public virtual void Show() { }

	public void U_GoToWarEventsTab() { }

}
