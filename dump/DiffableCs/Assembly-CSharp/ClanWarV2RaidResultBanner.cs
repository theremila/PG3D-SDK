//Type is in global namespace

internal sealed class ClanWarV2RaidResultBanner : BannerWindowWithBack
{
	[SerializeField]
	private GameObject state_Sucess; //Field offset: 0x1A8
	[SerializeField]
	private GameObject state_Defeatre; //Field offset: 0x1B0
	[SerializeField]
	private List<UILabel> stolenByMyClan; //Field offset: 0x1B8
	[SerializeField]
	private List<UILabel> fuelSpent; //Field offset: 0x1C0

	public ClanWarV2RaidResultBanner() { }

	public virtual void Back() { }

	public virtual void Show() { }

}
