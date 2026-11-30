namespace UnityEngine.Purchasing.Stores;

[NullableContext(1)]
internal interface IDeepLinkCheckoutSignal : IDisposable
{

	public Task<String> Task
	{
		 get { } //Length: 0
	}

	public Task<String> get_Task() { }

}
