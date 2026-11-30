namespace CubicId.Sdk.Core;

public sealed class ShowSwitchAccountDelegate : MulticastDelegate
{

	public ShowSwitchAccountDelegate(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(UserData localUser, UserData cloudUser, string cloudUserAccessToken, AsyncCallback callback, object object) { }

	public override void EndInvoke(IAsyncResult result) { }

	public override void Invoke(UserData localUser, UserData cloudUser, string cloudUserAccessToken) { }

}
