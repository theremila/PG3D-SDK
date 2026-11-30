namespace UnityEngine.Purchasing.WebshopService;

internal interface IWebshopServiceExceptionMapper
{

	public Task<T> InvokeAndMapServiceExceptions(Func<Task`1<T>> caller) { }

}
