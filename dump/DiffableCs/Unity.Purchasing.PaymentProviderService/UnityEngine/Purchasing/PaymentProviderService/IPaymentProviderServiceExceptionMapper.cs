namespace UnityEngine.Purchasing.PaymentProviderService;

internal interface IPaymentProviderServiceExceptionMapper
{

	public Task<T> InvokeAndMapServiceExceptions(Func<Task`1<T>> caller) { }

}
