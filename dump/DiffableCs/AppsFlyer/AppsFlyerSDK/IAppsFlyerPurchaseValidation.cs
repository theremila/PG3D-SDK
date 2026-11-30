namespace AppsFlyerSDK;

public interface IAppsFlyerPurchaseValidation
{

	public void didReceivePurchaseRevenueError(string error) { }

	public void didReceivePurchaseRevenueValidationInfo(string validationInfo) { }

}
