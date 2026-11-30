namespace UnityEngine.Purchasing;

public enum ProductFetchFailureReason : int
{
	ProviderUnavailable = 0,
	ProductsUnavailable = 1,
	Unknown = 2,
	UserNotAuthenticated = 3,
}
