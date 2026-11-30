namespace UsingTheirs.RemoteInspector;

[Extension]
public static class SerializationCustom
{

	public static object Deserialize(Type t, string serialized, string logHint = null) { }

	private static object Deserialize_Bounds(string serialized) { }

	private static object Deserialize_BoundsInt(string serialized) { }

	private static object Deserialize_Color(string serialized) { }

	private static object Deserialize_Cubemap(string serialized) { }

	private static object Deserialize_CubemapArray(string serialized) { }

	private static object Deserialize_Enum(Type t, string serialized) { }

	private static object Deserialize_Material(string serialized) { }

	private static object Deserialize_Rect(string serialized) { }

	private static object Deserialize_RectInt(string serialized) { }

	private static object Deserialize_string(string serialized) { }

	private static object Deserialize_Texture2D(string serialized) { }

	private static object Deserialize_Texture2DArray(string serialized) { }

	private static object Deserialize_Texture3D(string serialized) { }

	private static object Deserialize_Vector2(string serialized) { }

	private static object Deserialize_Vector2Int(string serialized) { }

	private static object Deserialize_Vector3(string serialized) { }

	private static object Deserialize_Vector3Int(string serialized) { }

	private static object Deserialize_Vector4(string serialized) { }

	public static List<Object> DeserializeArray(Type elementType, List<String> serialized) { }

	internal static T DeserializeResponse(Byte[] inBuf) { }

	public static object GetDefaultValue(Type type) { }

	[Extension]
	private static bool IsNull(object obj) { }

	public static string Serialize(Type t, object obj) { }

	public static string Serialize_Bounds(object obj) { }

	public static string Serialize_BoundsInt(object obj) { }

	public static string Serialize_Color(object obj) { }

	public static string Serialize_Cubemap(object obj) { }

	public static string Serialize_CubemapArray(object obj) { }

	public static string Serialize_Material(object obj) { }

	public static string Serialize_Rect(object obj) { }

	public static string Serialize_RectInt(object obj) { }

	public static string Serialize_string(object obj) { }

	public static string Serialize_Texture2D(object obj) { }

	public static string Serialize_Texture2DArray(object obj) { }

	public static string Serialize_Texture3D(object obj) { }

	public static string Serialize_Vector2(object obj) { }

	public static string Serialize_Vector2Int(object obj) { }

	public static string Serialize_Vector3(object obj) { }

	public static string Serialize_Vector3Int(object obj) { }

	public static string Serialize_Vector4(object obj) { }

	public static List<String> SerializeArray(Type elementType, IList list) { }

	internal static int SerializeResponse(ref Byte[] outBuf, T obj) { }

}
