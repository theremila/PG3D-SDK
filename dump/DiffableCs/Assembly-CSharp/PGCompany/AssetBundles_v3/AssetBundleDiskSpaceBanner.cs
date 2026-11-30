namespace PGCompany.AssetBundles_v3;

public class AssetBundleDiskSpaceBanner : BannerWindow
{
	[SerializeField]
	private UIButton _deviceMemoryButton; //Field offset: 0x1A0
	[SerializeField]
	private UIButton _tryAgainButton; //Field offset: 0x1A8
	[SerializeField]
	private UILabel _needSpaceLabel; //Field offset: 0x1B0

	public AssetBundleDiskSpaceBanner() { }

	public static bool CanShowBanner() { }

	protected virtual void OnDisable() { }

	protected virtual void OnEnable() { }

	public void U_Close() { }

	public void U_DeviceMemory() { }

	public void U_TryAgain() { }

	private static void 三东上丆丗与丌丈丂() { }

}
