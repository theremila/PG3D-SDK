namespace UnityEngine.Purchasing.PaymentProviderService;

internal class PaymentProviderException : PaymentProviderException
{
	internal T InnerError; //Field offset: 0x0

	internal PaymentProviderException`1(string message, T innerError) { }

}
