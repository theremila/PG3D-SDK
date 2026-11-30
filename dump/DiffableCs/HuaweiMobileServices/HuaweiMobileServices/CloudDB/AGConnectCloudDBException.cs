namespace HuaweiMobileServices.CloudDB;

public class AGConnectCloudDBException : JavaObjectWrapper
{

	public int Code
	{
		 get { } //Length: 103
	}

	public string ErrMsg
	{
		 get { } //Length: 103
	}

	public string Message
	{
		 get { } //Length: 103
	}

	public AGConnectCloudDBException(AndroidJavaObject javaObject) { }

	public AGConnectCloudDBException(string msg, int code) { }

	public int get_Code() { }

	public string get_ErrMsg() { }

	public string get_Message() { }

}
