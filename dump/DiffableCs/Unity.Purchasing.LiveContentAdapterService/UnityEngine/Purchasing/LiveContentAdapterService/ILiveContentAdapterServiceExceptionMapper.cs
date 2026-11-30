namespace UnityEngine.Purchasing.LiveContentAdapterService;

internal interface ILiveContentAdapterServiceExceptionMapper
{

	public Task<T> InvokeAndMapServiceExceptions(Func<Task`1<T>> caller) { }

}
