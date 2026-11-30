namespace HuaweiMobileServices.Crash;

public interface IAGConnectCrash
{

	public void EnableCrashCollection(bool enable) { }

	public void Log(string message) { }

	public void Log(int level, string message) { }

	public void RecordException(AndroidJavaObject throwable) { }

	public void SetCustomKey(string key, string value) { }

	public void SetCustomKey(string key, bool value) { }

	public void SetCustomKey(string key, double value) { }

	public void SetCustomKey(string key, float value) { }

	public void SetCustomKey(string key, int value) { }

	public void SetCustomKey(string key, long value) { }

	public void SetUserId(string userId) { }

	public void TestIt() { }

}
