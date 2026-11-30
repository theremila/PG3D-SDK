namespace UnityEngine.Purchasing;

[Nullable(0)]
[NullableContext(1)]
public static class UnityIAPServices
{

	public static void AddNewCustomStore(IStoreWrapper customStoreWrapper) { }

	public static IPurchaseService DefaultPurchase() { }

	public static IPurchaseService Purchase(string storeName) { }

	public static void SetStoreAsDefault(string storeName) { }

	public static StoreController StoreController(string storeName = null) { }

}
