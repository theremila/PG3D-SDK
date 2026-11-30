namespace UnityEngine.Purchasing.PaymentProviderService.Http;

[JsonConverter(typeof(JsonObjectConverter))]
[Preserve]
internal class JsonObject : IDeserializable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Object, IDeserializable> <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IDeserializable <GetNewJsonObjectResponse>b__6_0(object v) { }

	}

	[Preserve]
	internal object obj; //Field offset: 0x10

	[Preserve]
	internal JsonObject(object obj) { }

	internal static List<IDeserializable> GetNewJsonObjectResponse(List<Object> o) { }

}
