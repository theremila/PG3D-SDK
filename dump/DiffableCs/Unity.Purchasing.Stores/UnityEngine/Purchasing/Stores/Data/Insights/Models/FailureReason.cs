namespace UnityEngine.Purchasing.Stores.Data.Insights.Models;

internal enum FailureReason : int
{
	Unspecified = 0,
	PurchasingUnavailable = 1,
	ExistingPurchasePending = 2,
	ProductUnavailable = 3,
	SignatureInvalid = 4,
	UserCancelled = 5,
	PaymentDeclined = 6,
	DuplicateTransaction = 7,
	ValidationFailure = 8,
	StoreNotConnected = 9,
	PurchaseMissing = 10,
	Unknown = 11,
	UserNotAuthenticated = 12,
	NotSupported = 13,
	OrderCancelled = 14,
	OrderStateChanged = 15,
}
