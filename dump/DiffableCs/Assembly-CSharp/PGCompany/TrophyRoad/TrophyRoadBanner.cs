namespace PGCompany.TrophyRoad;

internal sealed class TrophyRoadBanner : BannerWindowWithBack
{
	[SerializeField]
	private TrophyRoadWindow _trophyRoadWindow; //Field offset: 0x1A8

	public TrophyRoadBanner() { }

	public virtual void Back() { }

	public virtual void Show() { }

}
