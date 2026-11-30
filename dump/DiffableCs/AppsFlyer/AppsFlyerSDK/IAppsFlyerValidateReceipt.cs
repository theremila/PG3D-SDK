namespace AppsFlyerSDK;

public interface IAppsFlyerValidateReceipt
{

	public void didFinishValidateReceipt(string result) { }

	public void didFinishValidateReceiptWithError(string error) { }

}
