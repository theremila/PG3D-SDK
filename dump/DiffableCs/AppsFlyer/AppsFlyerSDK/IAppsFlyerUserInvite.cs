namespace AppsFlyerSDK;

public interface IAppsFlyerUserInvite
{

	public void onInviteLinkGenerated(string link) { }

	public void onInviteLinkGeneratedFailure(string error) { }

	public void onOpenStoreLinkGenerated(string link) { }

}
