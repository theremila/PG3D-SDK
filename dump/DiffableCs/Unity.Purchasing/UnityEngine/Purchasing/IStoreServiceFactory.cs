namespace UnityEngine.Purchasing;

[NullableContext(1)]
internal interface IStoreServiceFactory
{

	public IStoreService Create(IStoreWrapper store, IRetryPolicy retryPolicy) { }

}
