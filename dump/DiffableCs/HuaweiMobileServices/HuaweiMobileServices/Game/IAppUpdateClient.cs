namespace HuaweiMobileServices.Game;

public interface IAppUpdateClient
{

	public void CheckAppUpdate(ICheckUpdateCallback checkUpdateCallback) { }

	public void ReleaseCallback() { }

	public void ShowUpdateDialog(AndroidJavaObject apkUpgradeInfo, bool mustBtnOne) { }

}
