namespace HuaweiMobileServices.APM;

public class CustomTrace : JavaObjectWrapper
{
	public static readonly AndroidJavaClass customTrace; //Field offset: 0x0

	private static CustomTrace() { }

	public CustomTrace(AndroidJavaObject javaObject) { }

	public CustomTrace() { }

	public long GetMeasure(string measureName) { }

	public string GetProperty(string propertyName) { }

	public Dictionary<String, Object> GetTraceProperties() { }

	public void IncrementMeasure(string measureName, long measureValue) { }

	public void PutMeasure(string measureName, long measureValue) { }

	public void PutProperty(string propertyName, string propertyValue) { }

	public void RemoveProperty(string propertyName) { }

	public void Start() { }

	public void Stop() { }

}
