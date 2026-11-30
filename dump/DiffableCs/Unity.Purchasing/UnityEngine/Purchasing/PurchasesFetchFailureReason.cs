namespace UnityEngine.Purchasing;

public enum PurchasesFetchFailureReason : int
{
	PurchasingUnavailable = 0,
	StoreNotConnected = 1,
	Unknown = 2,
	NotSupported = 3,
	UserNotAuthenticated = 4,
}
