//Type is in global namespace

internal sealed class Vip20MigrationBanner : BannerWindowWithBack
{
	[SerializeField]
	private UILabel _oldCountLabel; //Field offset: 0x1A8
	[SerializeField]
	private UILabel _newCountLabel; //Field offset: 0x1B0

	public Vip20MigrationBanner() { }

	public virtual void Back() { }

	public virtual void Show() { }

}
