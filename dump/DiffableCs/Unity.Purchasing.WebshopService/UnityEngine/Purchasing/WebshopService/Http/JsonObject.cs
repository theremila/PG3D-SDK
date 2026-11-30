namespace UnityEngine.Purchasing.WebshopService.Http;

[JsonConverter(typeof(JsonObjectConverter))]
[Preserve]
internal class JsonObject : IDeserializable
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

	}

	[Preserve]
	internal object obj; //Field offset: 0x10

	[Preserve]
	internal JsonObject(object obj) { }

}
