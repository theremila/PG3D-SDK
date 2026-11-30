namespace UnityEngine.Purchasing;

internal enum AppleStoreProductType : int
{
	NonConsumable = 0,
	Consumable = 1,
	NonRenewingSubscription = 2,
	AutoRenewingSubscription = 3,
	Unknown = -1,
}
