namespace UnityEngine.Purchasing;

internal interface IPurchaseServiceFactory
{

	public IPurchaseService Create(IStoreWrapper store) { }

}
