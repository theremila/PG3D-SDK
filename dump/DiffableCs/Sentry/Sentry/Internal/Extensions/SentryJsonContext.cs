namespace Sentry.Internal.Extensions;

[GeneratedCode("System.Text.Json.SourceGeneration", "8.0.10.46610")]
[JsonSerializable(typeof(Sentry.Internal.GrowableArray`1<System.Int32>))]
[JsonSerializable(typeof(System.Collections.Generic.Dictionary`2<System.String, System.Boolean>))]
[JsonSerializable(typeof(System.Collections.Generic.Dictionary`2<System.String, System.Object>))]
[Nullable(0)]
[NullableContext(1)]
internal class SentryJsonContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(0)]
		public static Func<GrowableArray`1<Int32>> <>9__7_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
		public static Func<Dictionary`2<String, Boolean>> <>9__12_0; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public static Func<Dictionary`2<String, Object>> <>9__17_0; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal Dictionary<String, Boolean> <Create_DictionaryStringBoolean>b__12_0() { }

		internal Dictionary<String, Object> <Create_DictionaryStringObject>b__17_0() { }

		[NullableContext(0)]
		internal GrowableArray<Int32> <Create_GrowableArrayInt32>b__7_0() { }

	}

	private static readonly JsonSerializerOptions s_defaultOptions; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly SentryJsonContext <Default>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[Nullable(2)]
	private readonly JsonSerializerOptions <GeneratedSerializerOptions>k__BackingField; //Field offset: 0x18

	[Nullable(2)]
	protected virtual JsonSerializerOptions GeneratedSerializerOptions
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
	}

	private static SentryJsonContext() { }

	public SentryJsonContext(JsonSerializerOptions options) { }

	private JsonTypeInfo<Boolean> Create_Boolean(JsonSerializerOptions options) { }

	private JsonTypeInfo<Dictionary`2<String, Boolean>> Create_DictionaryStringBoolean(JsonSerializerOptions options) { }

	private JsonTypeInfo<Dictionary`2<String, Object>> Create_DictionaryStringObject(JsonSerializerOptions options) { }

	private JsonTypeInfo<GrowableArray`1<Int32>> Create_GrowableArrayInt32(JsonSerializerOptions options) { }

	private JsonTypeInfo<Int32> Create_Int32(JsonSerializerOptions options) { }

	private JsonTypeInfo<Object> Create_Object(JsonSerializerOptions options) { }

	private JsonTypeInfo<String> Create_String(JsonSerializerOptions options) { }

	private void DictionaryStringBooleanSerializeHandler(Utf8JsonWriter writer, Dictionary<String, Boolean> value) { }

	private static JsonConverter ExpandConverter(Type type, JsonConverter converter, JsonSerializerOptions options, bool validateCanConvert = true) { }

	[CompilerGenerated]
	[NullableContext(2)]
	protected virtual JsonSerializerOptions get_GeneratedSerializerOptions() { }

	private static JsonConverter GetRuntimeConverterForType(Type type, JsonSerializerOptions options) { }

	public virtual JsonTypeInfo GetTypeInfo(Type type) { }

	private override JsonTypeInfo global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options) { }

	[NullableContext(0)]
	private void GrowableArrayInt32SerializeHandler(Utf8JsonWriter writer, GrowableArray<Int32> value) { }

	private static bool TryGetTypeInfoForRuntimeCustomConverter(JsonSerializerOptions options, out JsonTypeInfo<TJsonMetadataType>& jsonTypeInfo) { }

}
