namespace Newtonsoft.Json.Linq;

[Nullable(0)]
[NullableContext(1)]
internal class JRaw : JValue
{

	public JRaw(JRaw other) { }

	[NullableContext(2)]
	public JRaw(object rawJson) { }

	internal virtual JToken CloneToken() { }

	public static JRaw Create(JsonReader reader) { }

}
