//Type is in global namespace

internal enum LossReason : int
{
	None = -1,
	SimpleLoss = 0,
	SameIDConnected = 1,
	VersionDowngrade = 2,
	SessionExpired = 3,
}
