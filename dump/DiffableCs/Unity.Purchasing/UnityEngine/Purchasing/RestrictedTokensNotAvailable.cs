namespace UnityEngine.Purchasing;

public class RestrictedTokensNotAvailable : IapException
{

	public RestrictedTokensNotAvailable() { }

	[NullableContext(1)]
	public RestrictedTokensNotAvailable(string message) { }

}
