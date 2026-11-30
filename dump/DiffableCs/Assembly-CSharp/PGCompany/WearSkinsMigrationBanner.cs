namespace PGCompany;

internal sealed class WearSkinsMigrationBanner : BannerWindowWithBack
{
	[SerializeField]
	private TimerUI _timer; //Field offset: 0x1A8
	[SerializeField]
	private int _seconds; //Field offset: 0x1B0
	[SerializeField]
	private UILabel _buttonLabel; //Field offset: 0x1B8
	[SerializeField]
	private BoxCollider _boxCollider; //Field offset: 0x1C0

	public WearSkinsMigrationBanner() { }

	public virtual void Show() { }

	public void U_Back() { }

	[CompilerGenerated]
	private void 丑业丝丆七不丁丁丄() { }

}
