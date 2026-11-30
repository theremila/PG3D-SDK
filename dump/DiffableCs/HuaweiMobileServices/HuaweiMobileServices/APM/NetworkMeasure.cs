namespace HuaweiMobileServices.APM;

public class NetworkMeasure : JavaObjectWrapper
{
	public static readonly AndroidJavaClass networkMeasure; //Field offset: 0x0

	private static NetworkMeasure() { }

	public NetworkMeasure(AndroidJavaObject javaObject) { }

	public NetworkMeasure() { }

	public Dictionary<String, String> GetProperties() { }

	public string GetProperty(string propertyName) { }

	public void PutProperty(string propertyName, string propertyValue) { }

	public void RemoveProperty(string propertyName) { }

	public void SetBytesReceived(long bytesReceived) { }

	public void SetBytesSent(long btyesSent) { }

	public void SetContentType(string contentType) { }

	public void SetStatusCode(int statusCode) { }

	public void Start() { }

	public void Stop() { }

}
