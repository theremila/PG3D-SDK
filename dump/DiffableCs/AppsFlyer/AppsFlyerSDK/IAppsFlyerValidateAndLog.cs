namespace AppsFlyerSDK;

public interface IAppsFlyerValidateAndLog
{

	public void onValidateAndLogComplete(string result) { }

	public void onValidateAndLogFailure(string error) { }

}
