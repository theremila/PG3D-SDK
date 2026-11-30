namespace Xsolla.Subscriptions;

public enum SubscriptionStatus : int
{
	Unknown = 0,
	New = 1,
	Active = 2,
	Canceled = 3,
	NonRenewing = 4,
	Pause = 5,
}
