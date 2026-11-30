namespace UnityEngine.Purchasing.Security;

public class CrossPlatformValidator
{

	public CrossPlatformValidator(Byte[] googlePublicKey, Byte[] appleRootCert, string appBundleId) { }

	public IPurchaseReceipt[] Validate(string unityIAPReceipt) { }

}
