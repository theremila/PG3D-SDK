//Type is in global namespace

[DebuggerNonUserCode]
[EditorBrowsable(EditorBrowsableState::Never (1))]
[ExcludeFromCodeCoverage]
[Extension]
internal static class PolyfillExtensions
{
	[Nullable(1)]
	private static ConcurrentDictionary<ParameterInfo, NullabilityInfo> parameterCache; //Field offset: 0x0
	[Nullable(1)]
	private static ConcurrentDictionary<PropertyInfo, NullabilityInfo> propertyCache; //Field offset: 0x8
	[Nullable(1)]
	private static ConcurrentDictionary<EventInfo, NullabilityInfo> eventCache; //Field offset: 0x10
	[Nullable(1)]
	private static ConcurrentDictionary<FieldInfo, NullabilityInfo> fieldCache; //Field offset: 0x18

	private static PolyfillExtensions() { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.memoryextensions.contains#system-memoryextensions-contains-1(system-readonlyspan((-0))-0)")]
	[Extension]
	public static bool Contains(ReadOnlySpan<T> target, T value) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.string.contains#system-string-contains(system-string-system-stringcomparison)")]
	[Extension]
	public static bool Contains(string target, string value, StringComparison comparisonType) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.string.contains#system-string-contains(system-char)")]
	[Extension]
	public static bool Contains(string target, char value) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.io.stream.copytoasync#system-io-stream-copytoasync(system-io-stream-system-threading-cancellationtoken)")]
	[Extension]
	public static Task CopyToAsync(Stream target, Stream destination, CancellationToken cancellationToken = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.keyvaluepair-2.deconstruct")]
	[Extension]
	public static void Deconstruct(KeyValuePair<TKey, TValue> target, out TKey key, out TValue value) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.collectionextensions.getvalueordefault")]
	[Extension]
	public static TValue GetValueOrDefault(IReadOnlyDictionary<TKey, TValue> target, TKey key) { }

	[Extension]
	[NullableContext(1)]
	public static Stream ReadAsStream(HttpContent content, CancellationToken cancellationToken = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpcontent.readasstreamasync#system-net-http-httpcontent-readasstreamasync(system-threading-cancellationtoken)")]
	[Extension]
	public static Task<Stream> ReadAsStreamAsync(HttpContent target, CancellationToken cancellationToken = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.net.http.httpcontent.readasstringasync#system-net-http-httpcontent-readasstringasync(system-threading-cancellationtoken)")]
	[Extension]
	public static Task<String> ReadAsStringAsync(HttpContent target, CancellationToken cancellationToken = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.io.stream.readasync#system-io-stream-readasync(system-memory((system-byte))-system-threading-cancellationtoken)")]
	[Extension]
	public static ValueTask<Int32> ReadAsync(Stream target, Memory<Byte> buffer, CancellationToken cancellationToken = null) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.linq.enumerable.skiplast")]
	[Extension]
	public static IEnumerable<TSource> SkipLast(IEnumerable<TSource> target, int count) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.string.split#system-string-split(system-char-system-stringsplitoptions)")]
	[Extension]
	public static String[] Split(string target, char separator, StringSplitOptions options = 0) { }

	[Description("https://learn.microsoft.com/en-us/dotnet/api/system.string.split#system-string-split(system-char-system-int32-system-stringsplitoptions)")]
	[Extension]
	public static String[] Split(string target, char separator, int count, StringSplitOptions options = 0) { }

}
