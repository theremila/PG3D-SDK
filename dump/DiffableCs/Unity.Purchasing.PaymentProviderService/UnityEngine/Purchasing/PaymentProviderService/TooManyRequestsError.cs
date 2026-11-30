namespace UnityEngine.Purchasing.PaymentProviderService;

internal class TooManyRequestsError : HttpError
{
	internal readonly float SecondsToRetry; //Field offset: 0x18

	internal TooManyRequestsError(float secondsToRetry, long responseCode) { }

}
