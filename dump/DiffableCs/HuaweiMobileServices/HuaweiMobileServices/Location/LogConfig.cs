namespace HuaweiMobileServices.Location;

public class LogConfig : JavaObjectWrapper
{
	private static readonly AndroidJavaClass javaClass; //Field offset: 0x0

	private static LogConfig() { }

	public LogConfig(AndroidJavaObject javaObject) { }

	public LogConfig() { }

	public LogConfig(string logPath) { }

	public LogConfig(string logPath, int fileSize, int fileNum, int fileExpiredTime) { }

	public int GetFileExpiredTime() { }

	public int GetFileNum() { }

	public int GetFileSize() { }

	public string GetLogPath() { }

	public void SetFileExpiredTime(int fileExpiredTime) { }

	public void SetFileNum(int fileNum) { }

	public void SetFileSize(int fileSize) { }

	public void SetLogPath(string logPath) { }

}
