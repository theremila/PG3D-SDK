namespace HuaweiMobileServices.Crash;

internal class AGConnectCrashWrapper : JavaObjectWrapper, IAGConnectCrash
{

	public AGConnectCrashWrapper(AndroidJavaObject javaObject) { }

	public override void EnableCrashCollection(bool enable) { }

	public override void Log(string message) { }

	public override void Log(int level, string message) { }

	public override void RecordException(AndroidJavaObject throwable) { }

	public override void SetCustomKey(string key, string value) { }

	public override void SetCustomKey(string key, bool value) { }

	public override void SetCustomKey(string key, double value) { }

	public override void SetCustomKey(string key, float value) { }

	public override void SetCustomKey(string key, int value) { }

	public override void SetCustomKey(string key, long value) { }

	public override void SetUserId(string userId) { }

	public override void TestIt() { }

}
