namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
internal class StringEnumConverter : JsonConverter
{
	[CompilerGenerated]
	[Nullable(2)]
	private NamingStrategy <NamingStrategy>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private bool <AllowIntegerValues>k__BackingField; //Field offset: 0x18

	public bool AllowIntegerValues
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	[Nullable(2)]
	public NamingStrategy NamingStrategy
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 5
	}

	public virtual bool CanConvert(Type objectType) { }

	[CompilerGenerated]
	public bool get_AllowIntegerValues() { }

	[CompilerGenerated]
	[NullableContext(2)]
	public NamingStrategy get_NamingStrategy() { }

	public virtual object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	public virtual void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}
