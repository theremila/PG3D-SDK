namespace UnityEngine.Purchasing.LiveContentAdapterService.Http;

internal static class IsolatedJsonConvert
{

	[DebuggerStepThrough]
	public static T DeserializeObject(string value, JsonSerializerSettings settings) { }

	public static object DeserializeObject(string value, Type type, JsonSerializerSettings settings) { }

}
