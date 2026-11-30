//Type is in global namespace

internal sealed class GemsHarvesterBanner : BannerWindowWithBack
{
	[SerializeField]
	private GemsHarvesterActivatorView gemsHarvesterActivatorView; //Field offset: 0x1A8

	public GemsHarvesterBanner() { }

	public virtual void Back() { }

	public virtual void Show() { }

}
