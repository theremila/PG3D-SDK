namespace UnityEngine.Purchasing;

internal interface IProductServiceFactory
{

	public IProductService Create(IStoreWrapper store) { }

}
