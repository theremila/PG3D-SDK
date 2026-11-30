namespace Firebase.AppCheck;

internal sealed class AppCheckUtil
{
	public sealed class GetTokenFromCSharpDelegate : MulticastDelegate
	{

		public GetTokenFromCSharpDelegate(object object, IntPtr method) { }

		public override void Invoke(string appName, int key) { }

	}

	public sealed class TokenChangedDelegate : MulticastDelegate
	{

		public TokenChangedDelegate(object object, IntPtr method) { }

		public override void Invoke(string appName, IntPtr tokenCPtr) { }

	}


	public static void FinishGetTokenCallback(int key, string token, long expireMs, int errorCode, string errorMessage) { }

	public static void SetGetTokenCallback(GetTokenFromCSharpDelegate getTokenCallback) { }

}
