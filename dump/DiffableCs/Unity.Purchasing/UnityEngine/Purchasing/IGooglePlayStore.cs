namespace UnityEngine.Purchasing;

internal interface IGooglePlayStore : IStore
{

	public void SetChangeSubscriptionCallback(IGooglePlayChangeSubscriptionCallback changeSubscriptionCallback) { }

}
