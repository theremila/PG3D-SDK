namespace CubicId.Sdk.Core;

public sealed class SwitchAccountDelegate : MulticastDelegate
{

	public SwitchAccountDelegate(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(int accountId, string cubicIdAccessToken, AsyncCallback callback, object object) { }

	public override Task EndInvoke(IAsyncResult result) { }

	public override Task Invoke(int accountId, string cubicIdAccessToken) { }

}
