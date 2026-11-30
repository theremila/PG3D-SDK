//Type is in global namespace

internal sealed class AutoCollectBannerWindow : BannerWindow
{
	[SerializeField]
	private GoblinAutoCollectorUi _goblinAutoCollectorUi; //Field offset: 0x1A0

	public AutoCollectBannerWindow() { }

	protected virtual void Awake() { }

	public virtual void Show() { }

}
