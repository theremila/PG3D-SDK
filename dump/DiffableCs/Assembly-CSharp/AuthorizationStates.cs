//Type is in global namespace

public enum AuthorizationStates : int
{
	None = 0,
	Authorized = 1,
	Unauthorized = 2,
	AuthorizingWithHttp = 3,
	AuthorizingWithSessionKey = 4,
	AuthorizationForbidden = 5,
	WaitSocketAuthReponse = 6,
	AuthorizationRevoked = 7,
	Paused = 8,
	QuietAuth = 9,
	WaitQuietAuthResponse = 10,
}
