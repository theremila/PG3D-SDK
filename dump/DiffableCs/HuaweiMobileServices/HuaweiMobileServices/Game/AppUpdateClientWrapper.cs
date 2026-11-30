namespace HuaweiMobileServices.Game;

public class AppUpdateClientWrapper : JavaObjectWrapper, IAppUpdateClient
{

	public AppUpdateClientWrapper(AndroidJavaObject javaObject) { }

	public override void CheckAppUpdate(ICheckUpdateCallback checkUpdateCallback) { }

	public override void ReleaseCallback() { }

	public override void ShowUpdateDialog(AndroidJavaObject apkUpgradeInfo, bool mustBtnOne) { }

}
