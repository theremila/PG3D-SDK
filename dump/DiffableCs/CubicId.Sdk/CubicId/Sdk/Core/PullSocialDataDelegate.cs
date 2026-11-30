namespace CubicId.Sdk.Core;

public sealed class PullSocialDataDelegate : MulticastDelegate
{

	public PullSocialDataDelegate(object object, IntPtr method) { }

	public override IAsyncResult BeginInvoke(int uid, AsyncCallback callback, object object) { }

	public override Task<SocialData> EndInvoke(IAsyncResult result) { }

	public override Task<SocialData> Invoke(int uid) { }

}
