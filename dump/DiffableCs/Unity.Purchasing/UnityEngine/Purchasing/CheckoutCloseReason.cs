namespace UnityEngine.Purchasing;

public enum CheckoutCloseReason : int
{
	Unknown = 0,
	UserDismissed = 1,
	DeepLinkReturned = 2,
	LauncherFailed = 3,
}
