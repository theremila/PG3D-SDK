namespace System.Text.Json.Serialization.Converters;

internal sealed class IDictionaryOfTKeyTValueConverter : DictionaryDefaultConverter<TDictionary, TKey, TValue>
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c<TDictionary, TKey, TValue> <>9; //Field offset: 0x0
		public static Func<Object> <>9__4_0; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal object <ConfigureJsonTypeInfo>b__4_0() { }

	}


	internal virtual bool CanPopulate
	{
		internal get { } //Length: 3
	}

	public IDictionaryOfTKeyTValueConverter`3() { }

	internal virtual void ConfigureJsonTypeInfo(JsonTypeInfo jsonTypeInfo, JsonSerializerOptions options) { }

	internal virtual bool get_CanPopulate() { }

}
