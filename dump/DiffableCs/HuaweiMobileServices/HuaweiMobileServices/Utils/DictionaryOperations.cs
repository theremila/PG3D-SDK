namespace HuaweiMobileServices.Utils;

[Extension]
internal static class DictionaryOperations
{

	[Extension]
	internal static Dictionary<String, Object> AsDictionary(AndroidJavaObject javaList) { }

	[Extension]
	internal static AndroidJavaObject AsJavaHashMap(IDictionary<String, Object> dictionary) { }

	private static void mapPut(AndroidJavaObject k, KeyValuePair<String, Object> kvp, IntPtr putMethod, AndroidJavaObject javaMap, string obje) { }

	internal static Dictionary<String, Object> XMLtoDictionary(string xmlPath) { }

}
